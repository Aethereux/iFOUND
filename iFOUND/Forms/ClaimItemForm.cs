using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using iFOUND.Controls;
using iFOUND.Data;
using iFOUND.UI;

namespace iFOUND
{
    public partial class ClaimItemForm : PageForm
    {
        private const int MaxFileBytes = 5 * 1024 * 1024;
        private const int OthersID = -1;
        private const int NotSureID = 0;

        private int itemID;
        private int? reportID;
        private byte[] proofFile;
        private string proofFileName;
        private bool whereOtherShown;
        private bool proofOtherShown;

        // Designer sizes, so a bigger window can keep the photo's shape and the footer at the bottom
        private Size designSize;
        private Size designPhotoSize;
        private int designPhotoIconTop;
        private int designPhotoTextTop;
        private int designFromReportWidth;
        private Control[] footer;
        private int[] footerTops;

        public ClaimItemForm()
        {
            InitializeComponent();
            // Two lines are enough here, so no scroll bar like the design's text area
            txtBoxSecret.TextBox.ScrollBars = ScrollBars.None;

            designSize = ClientSize;
            designPhotoSize = pnlPhoto.Size;
            designPhotoIconTop = icoPhoto.Top;
            designPhotoTextTop = lblPhoto.Top;
            designFromReportWidth = pnlFromReport.Width;
            footer = new Control[] { pnlFooterLine, btnCancel, btnSend };
            footerTops = new int[footer.Length];
            for (int i = 0; i < footer.Length; i++)
                footerTops[i] = footer[i].Top;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (footer != null)
                FitToWindow();
        }

        // Runs after the page has been widened to the window
        private void FitToWindow()
        {
            int extraHeight = Math.Max(0, ClientSize.Height - designSize.Height);
            for (int i = 0; i < footer.Length; i++)
                footer[i].Top = footerTops[i] + extraHeight;
            btnCancel.Left = btnSend.Left - 10 - btnCancel.Width;

            // The note keeps its size against the right edge
            int right = pnlFromReport.Right;
            pnlFromReport.Width = designFromReportWidth;
            pnlFromReport.Left = right - designFromReportWidth;

            // A wider photo gets taller too, so the details under it move down
            int photoHeight = pnlPhoto.Width * designPhotoSize.Height / designPhotoSize.Width;
            int grow = photoHeight - pnlPhoto.Height;
            if (grow != 0)
            {
                foreach (Control control in pnlItem.Controls)
                {
                    if (control.Top >= pnlPhoto.Bottom)
                        control.Top += grow;
                }
                pnlPhoto.Height = photoHeight;
            }
            icoPhoto.Left = (pnlPhoto.Width - icoPhoto.Width) / 2;
            icoPhoto.Top = designPhotoIconTop + (photoHeight - designPhotoSize.Height) / 2;
            lblPhoto.Top = designPhotoTextTop + (photoHeight - designPhotoSize.Height) / 2;

            // The page layout puts back the tag's designer width, so it is sized to its text again
            tagStatus.Text = tagStatus.Text;
            lblItemNumber.Left = tagStatus.Right + 8;
            LayoutItemCard();
            icoInfo.Left = lblPhone.Right + 18;
            lblOpenClaims.Left = icoInfo.Right + 8;
        }

        // Claiming is part of browsing the found items, so Home stays lit
        public override string RailKey
        {
            get { return "StudentHome"; }
        }

        public override void OnPageShown(object data)
        {
            if (IsDesignMode)
                return;

            string itemNumber = data as string;
            DataRow item = itemNumber == null ? null : ItemRepository.GetPublicItem(itemNumber);
            if (item == null)
            {
                ShowError("This item is no longer in the office. It may have been given back to its owner.");
                GoTo("StudentHome");
                return;
            }

            ClearForm();
            DisplayItem(item);
            DisplayForm();
        }

        private void DisplayItem(DataRow item)
        {
            itemID = Convert.ToInt32(item["ItemID"]);
            string category = item["CategoryName"].ToString();

            icoPhoto.Icon = ItemCard.IconFor(category, item["ItemName"].ToString());
            picItem.Visible = false;
            if (Convert.ToBoolean(item["HasPhoto"]))
            {
                byte[] photo = ItemRepository.GetPhoto(itemID);
                if (photo != null)
                {
                    picItem.Image = Image.FromStream(new MemoryStream(photo));
                    picItem.Visible = true;
                }
            }

            tagStatus.Status = StatusTag.FromItemStatus(item["Status"].ToString());
            lblItemNumber.Text = item["ItemNumber"].ToString();
            lblItemNumber.Left = tagStatus.Right + 8;
            lblItemName.Text = item["ItemName"].ToString();
            lblCategory.Text = category;
            lblFoundAt.Text = item["FoundAt"].ToString();
            lblFoundOn.Text = Convert.ToDateTime(item["DateFound"]).ToString("MMM d");
            lblDescription.Text = item["PublicDescription"].ToString();

            int days = LookupRepository.GetSettingInt("ArchiveAfterDays", 60);
            lblKeep.Text = "Unclaimed items are kept for " + days + " days.";

            LayoutItemCard();
        }

        // The description decides how tall the card is
        private void LayoutItemCard()
        {
            lblDescription.Height = lblDescription.GetPreferredSize(new Size(lblDescription.Width, 0)).Height;
            pnlKeepLine.Top = lblDescription.Bottom + 11;
            icoKeep.Top = pnlKeepLine.Bottom + 10;
            lblKeep.Top = pnlKeepLine.Bottom + 10;
            pnlItem.Height = lblKeep.Bottom + 17;
        }

        private void DisplayForm()
        {
            User user = Session.CurrentUser;

            DataTable places = LookupRepository.GetLocations();
            DataRow others = places.NewRow();
            others["LocationID"] = OthersID;
            others["LocationName"] = "Others";
            places.Rows.Add(others);
            DataRow notSure = places.NewRow();
            notSure["LocationID"] = NotSureID;
            notSure["LocationName"] = "I’m not sure";
            places.Rows.Add(notSure);
            cboWhere.DisplayMember = "LocationName";
            cboWhere.ValueMember = "LocationID";
            cboWhere.DataSource = places;
            cboWhere.SelectedIndex = -1;

            // A matching lost report already says where, when and what is special about it
            DataRow report = ReportRepository.GetLostReportForItem(user.UserID, itemID);
            pnlFromReport.Visible = report != null;
            reportID = null;
            if (report != null)
            {
                reportID = Convert.ToInt32(report["ReportID"]);
                lblFromReport.Text = "Filled in from your report " + report["ReportNumber"];
                if (report["LocationID"] != DBNull.Value)
                    cboWhere.SelectedValue = report["LocationID"];
                else if (report["LocationOther"] != DBNull.Value)
                {
                    cboWhere.SelectedValue = OthersID;
                    txtBoxWhereOther.Text = report["LocationOther"].ToString();
                }
                dateLost.Value = Convert.ToDateTime(report["EventDate"]).Date;
                if (report["HiddenDetails"] != DBNull.Value)
                    txtBoxSecret.Text = report["HiddenDetails"].ToString();
            }

            if (String.IsNullOrEmpty(user.ContactNumber))
                lblPhone.Text = "Add your phone number in Account so the office can reach you.";
            else
                lblPhone.Text = "The office will reach you at " + user.ContactNumber;
            icoInfo.Left = lblPhone.Right + 18;
            lblOpenClaims.Left = icoInfo.Right + 8;

            int open = ClaimRepository.GetOpenClaimCount(user.UserID);
            int max = LookupRepository.GetSettingInt("MaxOpenClaims", 3);
            lblOpenClaims.Text = "You have " + open + " of " + max + " open claims.";
        }

        private void ClearForm()
        {
            whereOtherShown = ShowExtraBox(txtBoxWhereOther, false, whereOtherShown);
            txtBoxSecret.Text = "";
            dateLost.Value = null;
            chkReceipt.Checked = false;
            chkSerial.Checked = false;
            chkNameInside.Checked = false;
            chkOther.Checked = false;
            proofFile = null;
            proofFileName = null;
            lblFileHelp.Text = "No file chosen · JPG, PNG or PDF, up to 5 MB";
        }

        private void btnChooseFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Choose a proof file";
                dialog.Filter = "Photos or PDF (*.jpg, *.png, *.pdf)|*.jpg;*.jpeg;*.png;*.pdf";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                FileInfo info = new FileInfo(dialog.FileName);
                if (info.Length > MaxFileBytes)
                {
                    ShowError("That file is bigger than 5 MB. Choose a smaller photo or PDF.");
                    return;
                }

                // IT1811 file streams: read the whole file into a byte array for the database
                using (FileStream stream = new FileStream(dialog.FileName, FileMode.Open, FileAccess.Read))
                {
                    proofFile = new byte[stream.Length];
                    stream.Read(proofFile, 0, proofFile.Length);
                }
                proofFileName = info.Name;
                lblFileHelp.Text = info.Name + " · " + (info.Length / 1024) + " KB";
            }
        }

        private bool IsOthersPicked()
        {
            return cboWhere.SelectedIndex >= 0 && Convert.ToInt32(cboWhere.SelectedValue) == OthersID;
        }

        // The extra box has its own row, so everything from that row down moves to make room
        private bool ShowExtraBox(InputBox box, bool show, bool shown)
        {
            if (show == shown)
                return shown;

            int shift = box.Height + 8;
            if (!show)
                shift = -shift;
            foreach (Control control in pnlForm.Controls)
            {
                if (control != box && control.Top >= box.Top)
                    control.Top += shift;
            }
            pnlForm.Height += shift;
            box.Visible = show;
            if (!show)
                box.Text = "";
            return show;
        }

        private void cboWhere_SelectedIndexChanged(object sender, EventArgs e)
        {
            whereOtherShown = ShowExtraBox(txtBoxWhereOther, IsOthersPicked(), whereOtherShown);
            if (whereOtherShown)
                txtBoxWhereOther.Focus();
        }

        private void chkOther_CheckedChanged(object sender, EventArgs e)
        {
            proofOtherShown = ShowExtraBox(txtBoxOther, chkOther.Checked, proofOtherShown);
            if (proofOtherShown)
                txtBoxOther.Focus();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                // "I’m not sure" is saved as no place; "Others" keeps only the typed place
                int? lostAt = null;
                string lostAtOther = null;
                if (IsOthersPicked())
                {
                    lostAtOther = txtBoxWhereOther.Text.Trim();
                    if (lostAtOther.Length == 0)
                        throw new InvalidInputException("Type where you lost it, or choose a place from the list.");
                }
                else if (cboWhere.SelectedIndex >= 0 && Convert.ToInt32(cboWhere.SelectedValue) > 0)
                    lostAt = Convert.ToInt32(cboWhere.SelectedValue);

                DateTime? lostOn = dateLost.Value;
                if (dateLost.Text.Trim().Length > 0 && lostOn == null)
                    throw new InvalidInputException("Type the date like 11/28/2026, or pick it from the calendar.");
                if (lostOn != null && lostOn.Value.Date > AppClock.Today)
                    throw new InvalidInputException("The day you lost it can’t be later than today.");

                string details = txtBoxSecret.Text.Trim();
                if (details.Length == 0)
                    throw new InvalidInputException("Describe something only the owner would know, like a mark, a sticker or what’s inside.");
                if (chkOther.Checked && txtBoxOther.Text.Trim().Length == 0)
                    throw new InvalidInputException("Type what your other proof is, or untick Other.");

                int claimID;
                string claimNumber = ClaimRepository.SubmitClaim(itemID, Session.CurrentUser.UserID, details, reportID,
                    lostAt, lostAtOther, lostOn, null, out claimID);

                if (chkReceipt.Checked)
                    ClaimRepository.AddProof(claimID, "Receipt", null, null);
                if (chkSerial.Checked)
                    ClaimRepository.AddProof(claimID, "Serial", null, null);
                if (chkNameInside.Checked)
                    ClaimRepository.AddProof(claimID, "NameInside", null, null);
                if (chkOther.Checked)
                    ClaimRepository.AddProof(claimID, "Other", null, txtBoxOther.Text.Trim());
                if (proofFile != null)
                    ClaimRepository.AddProof(claimID, "Photo", proofFile, proofFileName);

                MessageBox.Show(this, "Your claim " + claimNumber + " was sent. The office will check your answers and let you know.",
                    "iFOUND", MessageBoxButtons.OK, MessageBoxIcon.Information);
                GoTo("MyTickets", claimNumber);
            }
            catch (InvalidInputException ex)
            {
                ShowError(ex.Message);
            }
            catch (SqlException ex)
            {
                // The procedure's own messages are written for the student ("You already have an open claim...")
                ShowError(ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            GoTo("StudentHome");
        }
    }
}
