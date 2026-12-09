using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using iFOUND.Controls;
using iFOUND.Data;
using iFOUND.UI;

namespace iFOUND
{
    public partial class ReportItemForm : PageForm
    {
        private const int MaxPhotoBytes = 5 * 1024 * 1024;
        // The "Others" row added to the place list; real places start at 1
        private const int OtherPlaceID = 0;
        private static readonly CultureInfo us = CultureInfo.GetCultureInfo("en-US");
        private static readonly string[] timeFormats = { "h:mm tt", "h:mmtt", "h tt", "htt", "H:mm" };

        private int? editReportID;
        private string editReportNumber;
        private byte[] photo;
        private bool hasSavedPhoto;
        // No longer asked on this screen, but an older report keeps what it saved
        private string hiddenDetails;
        private int otherCategoryID;
        private string officeHours = "Mon to Fri, 8:00 AM to 5:00 PM";

        // Designer sizes, so a bigger window keeps the footer at the bottom
        private Size designSize;
        private Control[] footer;
        private int[] footerTops;

        public ReportItemForm()
        {
            InitializeComponent();
            // Two lines are enough here, so no scroll bars like the design's text areas
            txtBoxDescribe.TextBox.ScrollBars = ScrollBars.None;

            designSize = ClientSize;
            footer = new Control[] { pnlFooterLine, icoPhone, lblPhone, btnCancel, btnSend };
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

            // The two choices share the row
            int pageWidth = Math.Max(ClientSize.Width, designSize.Width);
            chipLost.Width = (pageWidth - chipLost.Left * 2 - 12) / 2;
            chipFound.Left = chipLost.Right + 12;
            chipFound.Width = pageWidth - chipLost.Left - chipFound.Left;

            lblPhotoHelp.Left = btnChoosePhoto.Right + 12;
            lblPhotoHelp.Width = pnlForm.ClientSize.Width - 17 - lblPhotoHelp.Left;

            int fieldWidth = (grpWhereNow.Width - txtBoxHandedTo.Left - 17 - 16) / 2;
            txtBoxHandedTo.Width = fieldWidth;
            lblHandedPlace.Left = txtBoxHandedTo.Right + 16;
            cboHandedPlace.Left = lblHandedPlace.Left;
            cboHandedPlace.Width = fieldWidth;

            // The page layout puts back the tag's designer width, so it is sized to its text again
            tagStep1.Text = tagStep1.Text;
            PlaceMarks();
            LayoutSteps();
        }

        // data: "Lost" or "Found" for a new report, or a report number like RP-2026-0019 to change it
        public override void OnPageShown(object data)
        {
            if (IsDesignMode)
                return;

            string text = data as string;
            try
            {
                Dictionary<string, string> settings = LookupRepository.GetSettings();
                if (settings.ContainsKey("OfficeHours"))
                    officeHours = settings["OfficeHours"];
                DisplayLists();
                ClearForm();
                if (text != null && text.StartsWith("RP-"))
                    DisplayReport(text);
                else if (text == "Lost")
                    chipLost.Selected = true;
                else
                    chipFound.Selected = true;
                ShowMode();
                ShowOthers();
                DisplayPhone();
            }
            catch (SqlException ex)
            {
                ShowError("Could not load the report form. " + ex.Message);
            }
        }

        public override void RefreshPage()
        {
            DisplayPhone();
        }

        private void DisplayLists()
        {
            // "Other" goes last, after the real categories
            DataTable categories = LookupRepository.GetCategories();
            DataRow[] other = categories.Select("CategoryName = 'Other'");
            otherCategoryID = 0;
            if (other.Length > 0)
            {
                otherCategoryID = Convert.ToInt32(other[0]["CategoryID"]);
                categories.Rows.Remove(other[0]);
                DataRow others = categories.NewRow();
                others["CategoryID"] = otherCategoryID;
                others["CategoryName"] = "Others";
                categories.Rows.Add(others);
            }
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryID";
            cboCategory.DataSource = categories;

            DataTable places = LookupRepository.GetLocations();
            // A copy, so picking a place in one list doesn't move the other
            cboHandedPlace.DisplayMember = "LocationName";
            cboHandedPlace.ValueMember = "LocationID";
            cboHandedPlace.DataSource = places.Copy();

            DataRow otherPlace = places.NewRow();
            otherPlace["LocationID"] = OtherPlaceID;
            otherPlace["LocationName"] = "Others";
            places.Rows.Add(otherPlace);
            cboWhere.DisplayMember = "LocationName";
            cboWhere.ValueMember = "LocationID";
            cboWhere.DataSource = places;
        }

        private void ClearForm()
        {
            editReportID = null;
            editReportNumber = null;
            photo = null;
            hasSavedPhoto = false;
            hiddenDetails = null;
            lblTitle.Text = "Report an item";
            btnSend.Text = "Send report";
            chipLost.Enabled = true;
            chipFound.Enabled = true;
            txtBoxName.Text = "";
            cboCategory.SelectedIndex = -1;
            txtBoxCategoryOther.Text = "";
            cboWhere.SelectedIndex = -1;
            txtBoxWhereOther.Text = "";
            dateWhen.Value = null;
            txtBoxTime.Text = "";
            txtBoxDescribe.Text = "";
            lblPhotoHelp.Text = "No photo chosen · JPG or PNG, up to 5 MB";
            rdoHave.Checked = true;
            txtBoxHandedTo.Text = "";
            cboHandedPlace.SelectedIndex = -1;
        }

        private void DisplayReport(string reportNumber)
        {
            DataRow report = ReportRepository.GetReport(reportNumber, Session.CurrentUser.UserID);
            if (report == null)
            {
                ShowError("We couldn’t find report " + reportNumber + ".");
                chipFound.Selected = true;
                return;
            }

            editReportID = Convert.ToInt32(report["ReportID"]);
            editReportNumber = reportNumber;
            lblTitle.Text = "Change your report";
            btnSend.Text = "Save changes";
            if (report["ReportType"].ToString() == "Lost")
                chipLost.Selected = true;
            else
                chipFound.Selected = true;
            // A lost report can't become a found report
            chipLost.Enabled = false;
            chipFound.Enabled = false;

            txtBoxName.Text = report["ItemName"].ToString();
            cboCategory.SelectedValue = report["CategoryID"];
            txtBoxCategoryOther.Text = report["CategoryOther"].ToString();
            if (report["LocationOther"] != DBNull.Value)
            {
                cboWhere.SelectedValue = OtherPlaceID;
                txtBoxWhereOther.Text = report["LocationOther"].ToString();
            }
            else
            {
                cboWhere.SelectedValue = report["LocationID"];
            }

            DateTime eventDate = Convert.ToDateTime(report["EventDate"]);
            dateWhen.Value = eventDate.Date;
            txtBoxTime.Text = eventDate.ToString("hh:mm tt", us);
            txtBoxDescribe.Text = report["PublicDescription"].ToString();
            if (report["HiddenDetails"] != DBNull.Value)
                hiddenDetails = report["HiddenDetails"].ToString();

            hasSavedPhoto = Convert.ToInt32(report["HasPhoto"]) == 1;
            if (hasSavedPhoto)
                lblPhotoHelp.Text = "Your saved photo is kept";

            if (report["HandedTo"] != DBNull.Value)
            {
                rdoGave.Checked = true;
                txtBoxHandedTo.Text = report["HandedTo"].ToString();
                cboHandedPlace.SelectedIndex = cboHandedPlace.FindStringExact(report["HandedToPlace"].ToString());
            }
        }

        private void DisplayPhone()
        {
            string phone = Session.CurrentUser.ContactNumber;
            if (String.IsNullOrEmpty(phone))
                lblPhone.Text = "Add your phone number in Account so the office can reach you.";
            else
                lblPhone.Text = "The office can reach you at " + phone + " (from your account).";
        }

        // Lost and found reports ask the same things, only worded a little differently
        private void ShowMode()
        {
            bool lost = chipLost.Selected;
            lblName.Text = lost ? "What did you lose?" : "What did you find?";
            lblWhere.Text = lost ? "Where did you lose it?" : "Where did you find it?";
            PlaceMarks();
            txtBoxName.Placeholder = lost ? "e.g. Black umbrella" : "e.g. Pink pencil case";
            grpWhereNow.Visible = !lost;

            if (lost)
            {
                tagStep1.Status = TagStatus.Custom;
                tagStep1.CustomColors = TagStatus.InOffice;
                tagStep1.Text = "Still looking";
                lblStep2Text.Text = "Staff compare it with the items turned in. A possible match shows on your home page.";
                lblStep3Text.Text = "Open the match and press **This is mine** to claim it.";
            }
            else
            {
                tagStep1.Status = TagStatus.NotTurnedIn;
                lblStep2Text.Text = "Bring the item to the Lost & Found Office (" + officeHours + "). Staff will log it and keep it safe.";
                lblStep3Text.Text = "It appears in **Found on campus** so the owner can say “This is mine”.";
            }

            LayoutSteps();
        }

        // Each * sits right after its label, whatever the label's width
        private void PlaceMarks()
        {
            lblNameMark.Left = lblName.Right + 2;
            lblDateMark.Left = lblDate.Right + 2;
            lblTimeMark.Left = lblTime.Right + 2;
            lblCategoryMark.Left = lblCategory.Right + 2;
            lblWhereMark.Left = lblWhere.Right + 2;
            lblPhotoHint.Left = lblPhoto.Right + 2;
        }

        // The steps get taller or shorter with their text
        private void LayoutSteps()
        {
            lblStep2Text.Height = lblStep2Text.GetPreferredSize(new Size(lblStep2Text.Width, 0)).Height;
            lblStep3.Top = lblStep2Text.Bottom + 11;
            lblStep3Text.Top = lblStep3.Top;
            lblStep3Text.Height = lblStep3Text.GetPreferredSize(new Size(lblStep3Text.Width, 0)).Height;
            pnlNext.Height = lblStep3Text.Bottom + 17;
        }

        private bool OtherCategoryChosen()
        {
            return cboCategory.SelectedIndex >= 0 && Convert.ToInt32(cboCategory.SelectedValue) == otherCategoryID;
        }

        private bool OtherPlaceChosen()
        {
            return cboWhere.SelectedIndex >= 0 && Convert.ToInt32(cboWhere.SelectedValue) == OtherPlaceID;
        }

        // "Others" opens a box under the list; the fields below move down to make room
        private void ShowOthers()
        {
            bool otherCategory = OtherCategoryChosen();
            bool otherPlace = OtherPlaceChosen();
            txtBoxCategoryOther.Visible = otherCategory;
            txtBoxWhereOther.Visible = otherPlace;

            int top = txtBoxCategoryOther.Top;
            if (otherCategory || otherPlace)
                top = txtBoxCategoryOther.Bottom + 8;
            lblDescribe.Top = top;
            lblDescribeHint.Top = top + 2;
            txtBoxDescribe.Top = top + 25;
            lblPhoto.Top = top;
            lblPhotoHint.Top = top + 2;
            btnChoosePhoto.Top = top + 25;
            lblPhotoHelp.Top = top + 36;
            pnlForm.Height = txtBoxDescribe.Bottom + 17;
            grpWhereNow.Top = pnlForm.Bottom + 11;
        }

        private void cboOthers_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowOthers();
        }

        private void chipType_SelectedChanged(object sender, EventArgs e)
        {
            if (((Chip)sender).Selected)
                ShowMode();
        }

        private void rdoWhereNow_CheckedChanged(object sender, EventArgs e)
        {
            bool gave = rdoGave.Checked;
            txtBoxHandedTo.Enabled = gave;
            cboHandedPlace.Enabled = gave;
            lblHandedTo.ForeRole = gave ? ColorRole.Ink : ColorRole.Ink2;
            lblHandedPlace.ForeRole = gave ? ColorRole.Ink : ColorRole.Ink2;
            if (!gave)
            {
                txtBoxHandedTo.Text = "";
                cboHandedPlace.SelectedIndex = -1;
            }
        }

        private void btnChoosePhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Choose a photo of the item";
                dialog.Filter = "Photos (*.jpg, *.png)|*.jpg;*.jpeg;*.png";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                FileInfo info = new FileInfo(dialog.FileName);
                if (info.Length > MaxPhotoBytes)
                {
                    ShowError("That photo is bigger than 5 MB. Choose a smaller one.");
                    return;
                }

                using (FileStream stream = new FileStream(dialog.FileName, FileMode.Open, FileAccess.Read))
                {
                    photo = new byte[stream.Length];
                    stream.Read(photo, 0, photo.Length);
                }
                lblPhotoHelp.Text = info.Name + " · " + (info.Length / 1024) + " KB";
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            bool lost = chipLost.Selected;
            try
            {
                string itemName = txtBoxName.Text.Trim();
                if (itemName.Length == 0)
                    throw new InvalidInputException(lost ? "Type what you lost, like “Black umbrella”." : "Type what you found, like “Pink pencil case”.");

                DateTime? day = dateWhen.Value;
                if (day == null)
                    throw new InvalidInputException("Type the day it happened, like 11/30/2026, or pick it from the calendar.");
                DateTime time;
                if (!DateTime.TryParseExact(txtBoxTime.Text.Trim(), timeFormats, us, DateTimeStyles.None, out time))
                    throw new InvalidInputException("Type about what time it was, like 03:00 PM.");
                DateTime when = day.Value.Date + time.TimeOfDay;
                if (when > AppClock.Now)
                    throw new InvalidInputException("The date and time can’t be later than now.");

                if (cboCategory.SelectedIndex < 0)
                    throw new InvalidInputException("Choose a category.");
                string categoryOther = null;
                if (OtherCategoryChosen())
                {
                    categoryOther = txtBoxCategoryOther.Text.Trim();
                    if (categoryOther.Length == 0)
                        throw new InvalidInputException("Type what kind of item it is.");
                }

                if (cboWhere.SelectedIndex < 0)
                    throw new InvalidInputException(lost ? "Choose where you lost it." : "Choose where you found it.");
                int? locationID = null;
                string locationOther = null;
                if (OtherPlaceChosen())
                {
                    locationOther = txtBoxWhereOther.Text.Trim();
                    if (locationOther.Length == 0)
                        throw new InvalidInputException(lost ? "Type where you lost it." : "Type where you found it.");
                }
                else
                {
                    locationID = Convert.ToInt32(cboWhere.SelectedValue);
                }

                if (photo == null && !hasSavedPhoto)
                    throw new InvalidInputException(lost ? "Choose a photo of your item, or of one that looks like it." : "Choose a photo of the item so the owner can spot it.");

                string handedTo = null;
                string handedToPlace = null;
                if (!lost && rdoGave.Checked)
                {
                    handedTo = txtBoxHandedTo.Text.Trim();
                    if (handedTo.Length == 0)
                        throw new InvalidInputException("Type who has the item now.");
                    if (cboHandedPlace.SelectedIndex < 0)
                        throw new InvalidInputException("Choose where the office can find them.");
                    handedToPlace = cboHandedPlace.Text;
                }

                // An empty box is saved as NULL
                string description = txtBoxDescribe.Text.Trim();
                int categoryID = Convert.ToInt32(cboCategory.SelectedValue);
                int userID = Session.CurrentUser.UserID;

                string reportNumber;
                if (editReportID == null)
                {
                    reportNumber = ReportRepository.SubmitReport(lost ? "Lost" : "Found", userID, itemName, categoryID, categoryOther,
                        locationID, locationOther, when, description.Length == 0 ? null : description, hiddenDetails,
                        photo, handedTo, handedToPlace);
                    MessageBox.Show(this, "Your report " + reportNumber + " was sent.", "iFOUND",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    ReportRepository.UpdateReport(editReportID.Value, userID, itemName, categoryID, categoryOther,
                        locationID, locationOther, when, description.Length == 0 ? null : description, hiddenDetails,
                        photo, handedTo, handedToPlace);
                    reportNumber = editReportNumber;
                    MessageBox.Show(this, "Your report " + reportNumber + " was saved.", "iFOUND",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                GoTo("MyReports", reportNumber);
            }
            catch (InvalidInputException ex)
            {
                ShowError(ex.Message);
            }
            catch (SqlException ex)
            {
                ShowError("Could not save the report. " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            GoTo("StudentHome");
        }
    }
}
