using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;
using iFOUND.Controls;
using iFOUND.Data;
using iFOUND.UI;

namespace iFOUND
{
    public partial class GiveBackForm : PageForm
    {
        private const string SlipDateFormat = "MMM d, yyyy h:mm tt";

        // Walk-in: the owner has no ticket, so the item is found by its LF number
        private bool walkIn;
        private int itemID;
        private string itemNumber = "";
        private string itemName = "";
        private string ticketNumber = "";
        private int ownerID;
        private string ownerIDNumber = "";
        private bool hasSerial;

        // What the printed slip shows
        private string printSlipNumber;
        private string printDate;
        private string printItem;
        private string printGivenTo;
        private string printTicket;
        private string printGivenBy;

        // Designer places used when the page is wider or taller than it was drawn
        private readonly Dictionary<Control, Rectangle> fixedBounds = new Dictionary<Control, Rectangle>();
        private readonly int designWidth;
        private readonly int designHeight;
        private readonly int slipRightGap;
        private readonly int columnGap;
        private readonly int fieldInset;
        private readonly int fieldGap;
        private readonly int footerLineTop;
        private readonly int footerButtonTop;
        private readonly int cancelGap;

        public GiveBackForm()
        {
            InitializeComponent();
            txtBoxTicket.TextBox.KeyDown += txtBoxTicket_KeyDown;
            txtBoxTicket.TextBox.CharacterCasing = CharacterCasing.Upper;
            txtBoxIDNumber.TextChanged += whoField_TextChanged;
            txtBoxFullName.TextChanged += whoField_TextChanged;

            // The ticket row and the slip keep the size they were drawn at
            fixedBounds[lblTicket] = lblTicket.Bounds;
            fixedBounds[txtBoxTicket] = txtBoxTicket.Bounds;
            fixedBounds[btnFind] = btnFind.Bounds;
            fixedBounds[btnWalkIn] = btnWalkIn.Bounds;
            foreach (Control control in pnlSlip.Controls)
                fixedBounds[control] = control.Bounds;
            fixedBounds[pnlSlip] = pnlSlip.Bounds;

            designWidth = ClientSize.Width;
            designHeight = ClientSize.Height;
            slipRightGap = designWidth - pnlSlip.Right;
            columnGap = pnlSlip.Left - pnlWho.Right;
            fieldInset = txtBoxIDNumber.Left;
            fieldGap = txtBoxFullName.Left - txtBoxIDNumber.Right;
            footerLineTop = pnlFooterLine.Top;
            footerButtonTop = btnGiveBack.Top;
            cancelGap = btnGiveBack.Left - btnCancel.Right;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            // PageForm sets its size before InitializeComponent makes the controls
            if (pnlSlip == null)
                return;

            foreach (KeyValuePair<Control, Rectangle> pair in fixedBounds)
            {
                pair.Key.Left = pair.Value.Left;
                if (!pair.Key.AutoSize)
                    pair.Key.Width = pair.Value.Width;
            }

            // A paper slip keeps its proportions against the right edge; the form takes the rest
            pnlSlip.Left = Math.Max(ClientSize.Width, designWidth) - slipRightGap - pnlSlip.Width;
            lblSlipPreview.Left = pnlSlip.Left;
            pnlWho.Width = pnlSlip.Left - columnGap - pnlWho.Left;
            grpChecks.Width = pnlWho.Width;

            int fieldWidth = (pnlWho.Width - 2 * fieldInset - fieldGap) / 2;
            int rightColumn = pnlWho.Width - fieldInset - fieldWidth;
            txtBoxIDNumber.Width = fieldWidth;
            txtBoxContact.Width = fieldWidth;
            txtBoxFullName.SetBounds(rightColumn, txtBoxFullName.Top, fieldWidth, txtBoxFullName.Height);
            cboCourse.SetBounds(rightColumn, cboCourse.Top, fieldWidth, cboCourse.Height);
            lblFullName.Left = rightColumn;
            lblCourse.Left = rightColumn;

            // The footer stays at the bottom, with Cancel right beside Give back
            int extraHeight = Math.Max(ClientSize.Height - designHeight, 0);
            pnlFooterLine.Top = footerLineTop + extraHeight;
            btnOverride.Top = footerButtonTop + extraHeight;
            btnGiveBack.Top = footerButtonTop + extraHeight;
            btnCancel.Top = btnGiveBack.Top;
            btnCancel.Left = btnGiveBack.Left - cancelGap - btnCancel.Width;
        }

        public override void OnPageShown(object data)
        {
            if (IsDesignMode)
                return;

            string number = data as string;
            if (number == null)
                number = "";
            number = number.Trim().ToUpper();

            SetMode(number.StartsWith("LF-"));
            try
            {
                LoadCourses();
                lblSlipNumber.Text = ReleaseRepository.NextSlipNumber(AppClock.Today.Year);
            }
            catch (SqlException ex)
            {
                ShowError("The page could not be loaded.\n\n" + ex.Message);
            }

            // Opened from a pickup row: the ticket is already found, so the next step is checking the ID
            if (number.Length > 0)
            {
                txtBoxTicket.Text = number;
                FindNumber();
                chkID.Focus();
            }
            else
            {
                txtBoxTicket.Focus();
            }
        }

        public override void RefreshPage()
        {
            UpdateSlip();
        }

        private void SetMode(bool walkInMode)
        {
            walkIn = walkInMode;
            lblTicket.Text = walkIn ? "Item number" : "Claim ticket number";
            txtBoxTicket.Placeholder = walkIn ? "LF-0000" : "CT-2026-0000";
            btnFind.Text = walkIn ? "Find item" : "Find ticket";
            btnWalkIn.Text = walkIn ? "I have a claim ticket" : "No ticket? Start a walk-in claim";
            txtBoxTicket.Text = "";
            ClearItem();

            if (walkIn)
                SetBanner(ColorRole.Sel, ColorRole.Ink, FaIcon.CircleInfo, ColorRole.Link,
                    "Type the item number from its tag, then the owner’s ID number. Giving it back files and approves a claim for them.");
            else
                SetBanner(ColorRole.Sel, ColorRole.Ink, FaIcon.CircleInfo, ColorRole.Link,
                    "Type the claim ticket number the owner got, then choose **Find ticket**.");
        }

        private void ClearItem()
        {
            itemID = 0;
            itemNumber = "";
            itemName = "";
            ticketNumber = "";
            ownerID = 0;
            ownerIDNumber = "";
            hasSerial = false;

            txtBoxIDNumber.Text = "";
            txtBoxFullName.Text = "";
            txtBoxContact.Text = "";
            cboCourse.SelectedIndex = -1;
            txtBoxNotes.Text = "";
            chkID.Checked = false;
            chkComplete.Checked = false;
            ShowSerialCheck("");
            btnOverride.Visible = false;
            UpdateSlip();
        }

        private void SetBanner(ColorRole back, ColorRole ink, FaIcon icon, ColorRole iconRole, string text)
        {
            pnlBanner.BackRole = back;
            pnlBanner.BorderRole = back == ColorRole.Sel ? ColorRole.SelLine : ColorRole.Transparent;
            iconBanner.Icon = icon;
            iconBanner.ForeRole = iconRole;
            lblBanner.ForeRole = ink;
            lblBanner.Text = text;
        }

        private void ShowBad(string text)
        {
            SetBanner(ColorRole.BadBg, ColorRole.Bad, FaIcon.CircleXmark, ColorRole.Bad, text);
        }

        private void ShowSerialCheck(string serial)
        {
            hasSerial = serial.Length > 0;
            chkSerial.Checked = false;
            chkSerial.Enabled = hasSerial;
            chkSerial.Text = hasSerial ? "The serial number matches: " + serial : "This item has no serial number to check";
        }

        private void LoadCourses()
        {
            cboCourse.Items.Clear();
            foreach (DataRow row in UserRepository.GetCoursesAndDepartments().Rows)
                cboCourse.Items.Add(row["CourseOrDept"].ToString());
            cboCourse.SelectedIndex = -1;
        }

        private void SelectCourse(string course)
        {
            if (course.Length == 0)
            {
                cboCourse.SelectedIndex = -1;
                return;
            }
            if (!cboCourse.Items.Contains(course))
                cboCourse.Items.Add(course);
            cboCourse.SelectedItem = course;
        }

        private static string LockerText(DataRow row)
        {
            if (row["LockerCode"] == DBNull.Value)
                return "the office";
            return (row["LockerType"].ToString() == "Drawer" ? "Drawer " : "Locker ") + row["LockerCode"].ToString();
        }

        private void FindNumber()
        {
            string number = txtBoxTicket.Text.Trim().ToUpper();
            ClearItem();
            if (number.Length == 0)
            {
                ShowBad(walkIn ? "Type the item number from its tag first." : "Type the claim ticket number first.");
                return;
            }

            try
            {
                if (walkIn)
                    FindItem(number);
                else
                    FindTicket(number);
            }
            catch (SqlException ex)
            {
                ShowError("The search did not work.\n\n" + ex.Message);
            }
            UpdateSlip();
        }

        private void FindTicket(string number)
        {
            DataRow row = ClaimRepository.GetTicketForGiveBack(number);
            if (row == null)
            {
                ShowBad("There is no claim ticket **" + number + "**. Check the number with the owner.");
                return;
            }
            if (row["TicketStatus"].ToString() == "Used")
            {
                ShowBad("Ticket **" + number + "** was already used. The item was given back.");
                return;
            }
            DateTime expiresOn = Convert.ToDateTime(row["ExpiresOn"]);
            if (row["TicketStatus"].ToString() == "Expired" || expiresOn < AppClock.Now)
            {
                ShowBad("Ticket **" + number + "** expired on " + expiresOn.ToString("MMM d", CultureInfo.InvariantCulture) + ". The owner needs to claim the item again.");
                return;
            }
            if (row["ClaimStatus"].ToString() != "Approved")
            {
                ShowBad("The claim for ticket **" + number + "** is not approved.");
                return;
            }

            ticketNumber = number;
            itemID = Convert.ToInt32(row["ItemID"]);
            itemNumber = row["ItemNumber"].ToString();
            itemName = row["ItemName"].ToString();
            ownerID = Convert.ToInt32(row["OwnerID"]);
            ownerIDNumber = row["OwnerIDNumber"].ToString();

            txtBoxIDNumber.Text = ownerIDNumber;
            txtBoxFullName.Text = row["OwnerName"].ToString();
            txtBoxContact.Text = row["OwnerContact"].ToString();
            SelectCourse(row["OwnerCourse"].ToString());
            ShowSerialCheck(row["SerialNumber"].ToString());

            string approved = Convert.ToDateTime(row["DateReviewed"]).ToString("MMM d, h:mm tt", CultureInfo.InvariantCulture);
            SetBanner(ColorRole.OkBg, ColorRole.OkText, FaIcon.CircleCheck, ColorRole.OkText,
                "**Ticket found.** Approved by " + row["ReviewedByName"].ToString() + " on " + approved +
                ". Get the item from **" + LockerText(row) + "**.");
        }

        private void FindItem(string number)
        {
            DataRow row = ItemRepository.GetItemForDesk(number);
            if (row == null)
            {
                ShowBad("There is no item **" + number + "**. Check the number on the tag.");
                return;
            }

            string status = row["Status"].ToString();
            if (status == "Returned" || status == "Archived")
            {
                ShowBad("**" + number + "** was already given back or archived.");
                return;
            }

            if (status == "ReadyPickup")
            {
                ShowBad("**" + row["ItemName"].ToString() + "** has a claim ticket waiting. Give it back with the ticket instead.");
                return;
            }

            itemID = Convert.ToInt32(row["ItemID"]);
            itemNumber = row["ItemNumber"].ToString();
            itemName = row["ItemName"].ToString();
            ShowSerialCheck(row["SerialNumber"].ToString());
            btnOverride.Visible = Session.IsAdmin;

            SetBanner(ColorRole.OkBg, ColorRole.OkText, FaIcon.CircleCheck, ColorRole.OkText,
                "**Item found.** " + itemName + " (" + itemNumber + ") is in **" + LockerText(row) + "**. Type the owner’s ID number below.");
        }

        // A walk-in owner is found by the number on their school ID
        private void txtBoxIDNumber_Leave(object sender, EventArgs e)
        {
            string idNumber = txtBoxIDNumber.Text.Trim();
            if (!walkIn || idNumber.Length == 0 || idNumber == ownerIDNumber)
                return;

            try
            {
                DataRow user = UserRepository.GetUserByIDNumber(idNumber);
                ownerIDNumber = idNumber;
                ownerID = 0;
                if (user == null || !Convert.ToBoolean(user["IsActive"]))
                    return;

                ownerID = Convert.ToInt32(user["UserID"]);
                txtBoxFullName.Text = user["FullName"].ToString();
                txtBoxContact.Text = user["ContactNumber"].ToString();
                SelectCourse(user["CourseOrDept"].ToString());
            }
            catch (SqlException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void whoField_TextChanged(object sender, EventArgs e)
        {
            UpdateSlip();
        }

        private void UpdateSlip()
        {
            btnGiveBack.Enabled = itemID > 0;
            lblSlipDate.Text = AppClock.Now.ToString(SlipDateFormat, CultureInfo.InvariantCulture);
            lblSlipItem.Text = itemID > 0 ? itemName + " (" + itemNumber + ")" : "-";

            string name = txtBoxFullName.Text.Trim();
            string idNumber = txtBoxIDNumber.Text.Trim();
            if (name.Length > 0 && idNumber.Length > 0)
                lblSlipTo.Text = name + ", " + idNumber;
            else
                lblSlipTo.Text = name.Length > 0 ? name : (idNumber.Length > 0 ? idNumber : "-");

            if (walkIn)
                lblSlipTicket.Text = itemID > 0 ? "Walk-in claim" : "-";
            else
                lblSlipTicket.Text = ticketNumber.Length > 0 ? ticketNumber : "-";
            lblSlipBy.Text = Session.CurrentUser != null ? Session.CurrentUser.FullName : "";
        }

        private static string NullIfEmpty(string text)
        {
            text = text.Trim();
            return text.Length == 0 ? null : text;
        }

        private void ValidateGiveBack()
        {
            txtBoxIDNumber.HasError = false;
            txtBoxFullName.HasError = false;

            if (itemID == 0)
                throw new InvalidInputException(walkIn ? "Find the item first." : "Find the claim ticket first.");
            if (txtBoxIDNumber.Text.Trim().Length == 0)
            {
                txtBoxIDNumber.HasError = true;
                throw new InvalidInputException("Type the ID number of the person picking it up.");
            }
            if (txtBoxFullName.Text.Trim().Length == 0)
            {
                txtBoxFullName.HasError = true;
                throw new InvalidInputException("Type the full name of the person picking it up.");
            }
            if (!chkID.Checked)
                throw new InvalidInputException("Check their school ID first, then tick the box.");
            if (hasSerial && !chkSerial.Checked)
                throw new InvalidInputException("Check that the serial number matches, then tick the box.");
            if (!chkComplete.Checked)
                throw new InvalidInputException("Let the owner look at the item first, then tick the box.");
        }

        // The account of the person picking up, when they have one
        private int? ReceiverUserID(string idNumber)
        {
            if (ownerID > 0 && idNumber == ownerIDNumber)
                return ownerID;
            DataRow user = UserRepository.GetUserByIDNumber(idNumber);
            if (user == null)
                return null;
            return Convert.ToInt32(user["UserID"]);
        }

        private void btnGiveBack_Click(object sender, EventArgs e)
        {
            try
            {
                ValidateGiveBack();

                string name = txtBoxFullName.Text.Trim();
                string idNumber = txtBoxIDNumber.Text.Trim();
                string course = cboCourse.SelectedIndex >= 0 ? cboCourse.SelectedItem.ToString() : null;
                bool? serialChecked = null;
                if (hasSerial)
                    serialChecked = chkSerial.Checked;
                int givenBy = Session.CurrentUser.UserID;
                string slip;

                if (walkIn)
                {
                    int? claimantID = ReceiverUserID(idNumber);
                    if (claimantID == null)
                    {
                        txtBoxIDNumber.HasError = true;
                        throw new InvalidInputException("No account has the ID number " + idNumber + ". A walk-in claim needs the owner’s iFOUND account.");
                    }
                    string details = NullIfEmpty(txtBoxNotes.Text);
                    if (details == null)
                        details = "Walk-in claim at the front desk.";

                    slip = ReleaseRepository.GiveBackWalkIn(itemID, claimantID.Value, details, name, idNumber,
                        NullIfEmpty(txtBoxContact.Text), course, chkID.Checked, serialChecked, chkComplete.Checked,
                        NullIfEmpty(txtBoxNotes.Text), givenBy, out ticketNumber);
                }
                else
                {
                    slip = ReleaseRepository.GiveBack(ticketNumber, itemID, name, idNumber, ReceiverUserID(idNumber),
                        NullIfEmpty(txtBoxContact.Text), course, chkID.Checked, serialChecked, chkComplete.Checked,
                        NullIfEmpty(txtBoxNotes.Text), givenBy);
                }

                PrintSlip(slip, name + ", " + idNumber, ticketNumber);
                GoTo(Pages.HomeFor(Session.CurrentUser));
            }
            catch (InvalidInputException ex)
            {
                ShowError(ex.Message);
            }
            catch (SqlException ex)
            {
                ShowError("The item could not be given back.\n\n" + ex.Message);
            }
        }

        private void btnOverride_Click(object sender, EventArgs e)
        {
            if (itemID == 0 || !Session.IsAdmin)
                return;

            using (GiveBackOverrideDialog dialog = new GiveBackOverrideDialog(itemNumber, itemName))
            {
                if (DialogHost.ShowModal(this, dialog) != DialogResult.OK)
                    return;

                try
                {
                    bool? serialChecked = null;
                    if (hasSerial)
                        serialChecked = chkSerial.Checked;
                    string course = cboCourse.SelectedIndex >= 0 ? cboCourse.SelectedItem.ToString() : null;

                    string slip = ReleaseRepository.GiveBackOverride(itemID, dialog.GivenTo, dialog.IDNumber,
                        ReceiverUserID(dialog.IDNumber), NullIfEmpty(txtBoxContact.Text), course, chkID.Checked,
                        serialChecked, chkComplete.Checked, NullIfEmpty(txtBoxNotes.Text), Session.CurrentUser.UserID,
                        dialog.Reason);

                    PrintSlip(slip, dialog.GivenTo + ", " + dialog.IDNumber, "None (given back by admin)");
                    GoTo(Pages.HomeFor(Session.CurrentUser));
                }
                catch (SqlException ex)
                {
                    ShowError("The item could not be given back.\n\n" + ex.Message);
                }
            }
        }

        private void PrintSlip(string slipNumber, string givenTo, string ticket)
        {
            printSlipNumber = slipNumber;
            printDate = AppClock.Now.ToString(SlipDateFormat, CultureInfo.InvariantCulture);
            printItem = itemName + " (" + itemNumber + ")";
            printGivenTo = givenTo;
            printTicket = ticket;
            printGivenBy = Session.CurrentUser.FullName;

            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                preview.Document = printSlipDocument;
                preview.Text = "Release slip " + slipNumber;
                preview.ShowDialog(TopLevelControl);
            }
        }

        // Black and white only, laid out like the preview. Page units are 1/100 inch,
        // so the design's pixel sizes are used as they are and fonts are in points.
        private void printSlipDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            int left = e.MarginBounds.Left;
            int top = e.MarginBounds.Top;
            Rectangle slip = new Rectangle(left, top, 400, 270);

            using (Pen thin = new Pen(Color.Black, 1))
            using (Pen thick = new Pen(Color.Black, 2))
            using (Font brand = new Font(AppFonts.RubikExtraBold, 12F, FontStyle.Regular, GraphicsUnit.Point))
            using (Font number = new Font(AppFonts.RubikSemiBold, 9.5F, FontStyle.Regular, GraphicsUnit.Point))
            using (Font small = new Font(AppFonts.Nunito, 9F, FontStyle.Regular, GraphicsUnit.Point))
            using (Font text = new Font(AppFonts.Nunito, 10F, FontStyle.Regular, GraphicsUnit.Point))
            using (Font bold = new Font(AppFonts.Nunito, 10F, FontStyle.Bold, GraphicsUnit.Point))
            using (StringFormat right = new StringFormat())
            {
                right.Alignment = StringAlignment.Far;
                g.DrawRectangle(thin, slip);

                LogoMark.Draw(g, new Rectangle(left + 21, top + 19, 34, 34), LogoStyle.PrintBlack);
                g.DrawString("iFOUND · Release Slip", brand, Brushes.Black, left + 63, top + 17);
                g.DrawString("STI Lost & Found Office", small, Brushes.Black, left + 64, top + 37);
                g.DrawString(printSlipNumber, number, Brushes.Black, new RectangleF(left + 200, top + 18, 180, 20), right);
                g.DrawString(printDate, small, Brushes.Black, new RectangleF(left + 180, top + 34, 200, 20), right);
                g.DrawLine(thick, left + 21, top + 64, left + 379, top + 64);

                string[] captions = { "Item", "Given to", "Claim ticket", "Given by" };
                string[] values = { printItem, printGivenTo, printTicket, printGivenBy };
                for (int i = 0; i < captions.Length; i++)
                {
                    int y = top + 77 + i * 24;
                    g.DrawString(captions[i], text, Brushes.Black, left + 20, y);
                    g.DrawString(values[i], bold, Brushes.Black, new RectangleF(left + 122, y, 258, 20));
                }

                g.DrawString("I received this item and confirm it is mine.", small, Brushes.Black, left + 20, top + 179);
                g.DrawLine(thin, left + 21, top + 230, left + 191, top + 230);
                g.DrawLine(thin, left + 209, top + 230, left + 379, top + 230);
                g.DrawString("Owner’s signature", small, Brushes.Black, left + 20, top + 235);
                g.DrawString("Staff signature", small, Brushes.Black, left + 208, top + 235);
            }
            e.HasMorePages = false;
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            FindNumber();
        }

        private void txtBoxTicket_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                FindNumber();
            }
        }

        private void btnWalkIn_Click(object sender, EventArgs e)
        {
            SetMode(!walkIn);
            txtBoxTicket.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            GoTo(Pages.HomeFor(Session.CurrentUser));
        }
    }
}
