namespace iFOUND
{
    partial class GiveBackForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblContext = new iFOUND.Controls.ThemedLabel();
            this.lblTitle = new iFOUND.Controls.ThemedLabel();
            this.lblTicket = new iFOUND.Controls.ThemedLabel();
            this.txtBoxTicket = new iFOUND.Controls.InputBox();
            this.btnFind = new iFOUND.Controls.ActionButton();
            this.btnWalkIn = new iFOUND.Controls.ActionButton();
            this.pnlBanner = new iFOUND.Controls.ThemedPanel();
            this.iconBanner = new iFOUND.Controls.IconBox();
            this.lblBanner = new iFOUND.Controls.MarkupLabel();
            this.pnlWho = new iFOUND.Controls.ThemedPanel();
            this.lblWhoTitle = new iFOUND.Controls.ThemedLabel();
            this.lblIDNumber = new iFOUND.Controls.ThemedLabel();
            this.txtBoxIDNumber = new iFOUND.Controls.InputBox();
            this.lblFullName = new iFOUND.Controls.ThemedLabel();
            this.txtBoxFullName = new iFOUND.Controls.InputBox();
            this.lblContact = new iFOUND.Controls.ThemedLabel();
            this.txtBoxContact = new iFOUND.Controls.InputBox();
            this.lblCourse = new iFOUND.Controls.ThemedLabel();
            this.cboCourse = new iFOUND.Controls.ThemedComboBox();
            this.grpChecks = new iFOUND.Controls.ThemedGroupBox();
            this.chkID = new iFOUND.Controls.ThemedCheckBox();
            this.chkSerial = new iFOUND.Controls.ThemedCheckBox();
            this.chkComplete = new iFOUND.Controls.ThemedCheckBox();
            this.lblNotes = new iFOUND.Controls.ThemedLabel();
            this.lblNotesHint = new iFOUND.Controls.ThemedLabel();
            this.txtBoxNotes = new iFOUND.Controls.InputBox();
            this.lblSlipPreview = new iFOUND.Controls.ThemedLabel();
            this.pnlSlip = new iFOUND.Controls.ThemedPanel();
            this.logoSlip = new iFOUND.Controls.LogoMark();
            this.lblSlipBrand = new iFOUND.Controls.ThemedLabel();
            this.lblSlipOffice = new iFOUND.Controls.ThemedLabel();
            this.lblSlipNumber = new iFOUND.Controls.ThemedLabel();
            this.lblSlipDate = new iFOUND.Controls.ThemedLabel();
            this.pnlSlipRule = new iFOUND.Controls.ThemedPanel();
            this.lblSlipItemCaption = new iFOUND.Controls.ThemedLabel();
            this.lblSlipItem = new iFOUND.Controls.ThemedLabel();
            this.lblSlipToCaption = new iFOUND.Controls.ThemedLabel();
            this.lblSlipTo = new iFOUND.Controls.ThemedLabel();
            this.lblSlipTicketCaption = new iFOUND.Controls.ThemedLabel();
            this.lblSlipTicket = new iFOUND.Controls.ThemedLabel();
            this.lblSlipByCaption = new iFOUND.Controls.ThemedLabel();
            this.lblSlipBy = new iFOUND.Controls.ThemedLabel();
            this.lblSlipConfirm = new iFOUND.Controls.ThemedLabel();
            this.pnlOwnerSignLine = new iFOUND.Controls.ThemedPanel();
            this.lblOwnerSign = new iFOUND.Controls.ThemedLabel();
            this.pnlStaffSignLine = new iFOUND.Controls.ThemedPanel();
            this.lblStaffSign = new iFOUND.Controls.ThemedLabel();
            this.pnlFooterLine = new iFOUND.Controls.ThemedPanel();
            this.btnOverride = new iFOUND.Controls.ActionButton();
            this.btnCancel = new iFOUND.Controls.ActionButton();
            this.btnGiveBack = new iFOUND.Controls.ActionButton();
            this.printSlipDocument = new System.Drawing.Printing.PrintDocument();
            this.pnlBanner.SuspendLayout();
            this.pnlWho.SuspendLayout();
            this.grpChecks.SuspendLayout();
            this.pnlSlip.SuspendLayout();
            this.SuspendLayout();
            //
            // lblContext
            //
            this.lblContext.AutoSize = true;
            this.lblContext.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblContext.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblContext.Location = new System.Drawing.Point(24, 19);
            this.lblContext.Name = "lblContext";
            this.lblContext.Size = new System.Drawing.Size(236, 18);
            this.lblContext.TabIndex = 0;
            this.lblContext.Text = "Front desk · The owner is at the desk";
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Rubik SemiBold", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.Location = new System.Drawing.Point(24, 37);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(206, 29);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Give an item back";
            //
            // lblTicket
            //
            this.lblTicket.AutoSize = true;
            this.lblTicket.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTicket.Location = new System.Drawing.Point(24, 94);
            this.lblTicket.Name = "lblTicket";
            this.lblTicket.Size = new System.Drawing.Size(136, 17);
            this.lblTicket.TabIndex = 2;
            this.lblTicket.Text = "Claim ticket number";
            //
            // txtBoxTicket
            //
            this.txtBoxTicket.Font = new System.Drawing.Font("Rubik SemiBold", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxTicket.Location = new System.Drawing.Point(169, 83);
            this.txtBoxTicket.MaxLength = 15;
            this.txtBoxTicket.Name = "txtBoxTicket";
            this.txtBoxTicket.Placeholder = "CT-2026-0000";
            this.txtBoxTicket.Size = new System.Drawing.Size(200, 40);
            this.txtBoxTicket.TabIndex = 3;
            //
            // btnFind
            //
            this.btnFind.Icon = iFOUND.UI.FaIcon.MagnifyingGlass;
            this.btnFind.Location = new System.Drawing.Point(379, 83);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(127, 40);
            this.btnFind.TabIndex = 4;
            this.btnFind.Text = "Find ticket";
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            //
            // btnWalkIn
            //
            this.btnWalkIn.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnWalkIn.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnWalkIn.Location = new System.Drawing.Point(516, 83);
            this.btnWalkIn.Name = "btnWalkIn";
            this.btnWalkIn.Size = new System.Drawing.Size(239, 40);
            this.btnWalkIn.TabIndex = 5;
            this.btnWalkIn.Text = "No ticket? Start a walk-in claim";
            this.btnWalkIn.Click += new System.EventHandler(this.btnWalkIn_Click);
            //
            // pnlBanner
            //
            this.pnlBanner.BackRole = iFOUND.UI.ColorRole.OkBg;
            this.pnlBanner.Controls.Add(this.iconBanner);
            this.pnlBanner.Controls.Add(this.lblBanner);
            this.pnlBanner.CornerRadius = 4;
            this.pnlBanner.Location = new System.Drawing.Point(24, 137);
            this.pnlBanner.Name = "pnlBanner";
            this.pnlBanner.Size = new System.Drawing.Size(1222, 39);
            this.pnlBanner.TabIndex = 6;
            //
            // iconBanner
            //
            this.iconBanner.ForeRole = iFOUND.UI.ColorRole.OkText;
            this.iconBanner.Icon = iFOUND.UI.FaIcon.CircleCheck;
            this.iconBanner.IconSize = 17F;
            this.iconBanner.Location = new System.Drawing.Point(14, 10);
            this.iconBanner.Name = "iconBanner";
            this.iconBanner.Size = new System.Drawing.Size(18, 19);
            this.iconBanner.TabIndex = 0;
            //
            // lblBanner
            //
            this.lblBanner.ForeRole = iFOUND.UI.ColorRole.OkText;
            this.lblBanner.Location = new System.Drawing.Point(41, 9);
            this.lblBanner.Name = "lblBanner";
            this.lblBanner.Size = new System.Drawing.Size(1170, 20);
            this.lblBanner.TabIndex = 1;
            this.lblBanner.Text = "**Ticket found.** Approved by R. Villanueva on Dec 2, 10:05 AM. Get the item from **Locker L-03**.";
            //
            // pnlWho
            //
            this.pnlWho.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlWho.Controls.Add(this.lblWhoTitle);
            this.pnlWho.Controls.Add(this.lblIDNumber);
            this.pnlWho.Controls.Add(this.txtBoxIDNumber);
            this.pnlWho.Controls.Add(this.lblFullName);
            this.pnlWho.Controls.Add(this.txtBoxFullName);
            this.pnlWho.Controls.Add(this.lblContact);
            this.pnlWho.Controls.Add(this.txtBoxContact);
            this.pnlWho.Controls.Add(this.lblCourse);
            this.pnlWho.Controls.Add(this.cboCourse);
            this.pnlWho.CornerRadius = 4;
            this.pnlWho.Location = new System.Drawing.Point(24, 190);
            this.pnlWho.Name = "pnlWho";
            this.pnlWho.Size = new System.Drawing.Size(808, 191);
            this.pnlWho.TabIndex = 7;
            //
            // lblWhoTitle
            //
            this.lblWhoTitle.AutoSize = true;
            this.lblWhoTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblWhoTitle.Location = new System.Drawing.Point(17, 13);
            this.lblWhoTitle.Name = "lblWhoTitle";
            this.lblWhoTitle.Size = new System.Drawing.Size(150, 19);
            this.lblWhoTitle.TabIndex = 0;
            this.lblWhoTitle.Text = "Who is picking it up";
            //
            // lblIDNumber
            //
            this.lblIDNumber.AutoSize = true;
            this.lblIDNumber.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblIDNumber.Location = new System.Drawing.Point(17, 42);
            this.lblIDNumber.Name = "lblIDNumber";
            this.lblIDNumber.Size = new System.Drawing.Size(190, 17);
            this.lblIDNumber.TabIndex = 1;
            this.lblIDNumber.Text = "Student or employee number";
            //
            // txtBoxIDNumber
            //
            this.txtBoxIDNumber.Location = new System.Drawing.Point(17, 65);
            this.txtBoxIDNumber.MaxLength = 20;
            this.txtBoxIDNumber.Name = "txtBoxIDNumber";
            this.txtBoxIDNumber.Size = new System.Drawing.Size(380, 40);
            this.txtBoxIDNumber.TabIndex = 2;
            this.txtBoxIDNumber.Leave += new System.EventHandler(this.txtBoxIDNumber_Leave);
            //
            // lblFullName
            //
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFullName.Location = new System.Drawing.Point(411, 42);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(66, 17);
            this.lblFullName.TabIndex = 3;
            this.lblFullName.Text = "Full name";
            //
            // txtBoxFullName
            //
            this.txtBoxFullName.Location = new System.Drawing.Point(411, 65);
            this.txtBoxFullName.MaxLength = 100;
            this.txtBoxFullName.Name = "txtBoxFullName";
            this.txtBoxFullName.Size = new System.Drawing.Size(380, 40);
            this.txtBoxFullName.TabIndex = 4;
            //
            // lblContact
            //
            this.lblContact.AutoSize = true;
            this.lblContact.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblContact.Location = new System.Drawing.Point(17, 113);
            this.lblContact.Name = "lblContact";
            this.lblContact.Size = new System.Drawing.Size(108, 17);
            this.lblContact.TabIndex = 5;
            this.lblContact.Text = "Contact number";
            //
            // txtBoxContact
            //
            this.txtBoxContact.Location = new System.Drawing.Point(17, 136);
            this.txtBoxContact.MaxLength = 20;
            this.txtBoxContact.Name = "txtBoxContact";
            this.txtBoxContact.Size = new System.Drawing.Size(380, 40);
            this.txtBoxContact.TabIndex = 6;
            //
            // lblCourse
            //
            this.lblCourse.AutoSize = true;
            this.lblCourse.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCourse.Location = new System.Drawing.Point(411, 113);
            this.lblCourse.Name = "lblCourse";
            this.lblCourse.Size = new System.Drawing.Size(143, 17);
            this.lblCourse.TabIndex = 7;
            this.lblCourse.Text = "Course or department";
            //
            // cboCourse
            //
            this.cboCourse.ItemHeight = 34;
            this.cboCourse.Location = new System.Drawing.Point(411, 136);
            this.cboCourse.Name = "cboCourse";
            this.cboCourse.Placeholder = "Choose a course or department";
            this.cboCourse.Size = new System.Drawing.Size(380, 40);
            this.cboCourse.TabIndex = 8;
            //
            // grpChecks
            //
            this.grpChecks.Controls.Add(this.chkID);
            this.grpChecks.Controls.Add(this.chkSerial);
            this.grpChecks.Controls.Add(this.chkComplete);
            this.grpChecks.Controls.Add(this.lblNotes);
            this.grpChecks.Controls.Add(this.lblNotesHint);
            this.grpChecks.Controls.Add(this.txtBoxNotes);
            this.grpChecks.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.grpChecks.Location = new System.Drawing.Point(24, 392);
            this.grpChecks.Name = "grpChecks";
            this.grpChecks.Size = new System.Drawing.Size(808, 211);
            this.grpChecks.TabIndex = 8;
            this.grpChecks.TabStop = false;
            this.grpChecks.Text = "Check before giving it back";
            //
            // chkID
            //
            this.chkID.CheckedRole = iFOUND.UI.ColorRole.Ok;
            this.chkID.CheckInkRole = iFOUND.UI.ColorRole.OkInk;
            this.chkID.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chkID.Location = new System.Drawing.Point(17, 30);
            this.chkID.Name = "chkID";
            this.chkID.Size = new System.Drawing.Size(560, 24);
            this.chkID.TabIndex = 0;
            this.chkID.TextGap = 7;
            this.chkID.Text = "The school ID matches the name and number above";
            //
            // chkSerial
            //
            this.chkSerial.CheckedRole = iFOUND.UI.ColorRole.Ok;
            this.chkSerial.CheckInkRole = iFOUND.UI.ColorRole.OkInk;
            this.chkSerial.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chkSerial.Location = new System.Drawing.Point(17, 58);
            this.chkSerial.Name = "chkSerial";
            this.chkSerial.Size = new System.Drawing.Size(560, 24);
            this.chkSerial.TabIndex = 1;
            this.chkSerial.TextGap = 7;
            this.chkSerial.Text = "The serial number matches: 7Z14A0391";
            //
            // chkComplete
            //
            this.chkComplete.CheckedRole = iFOUND.UI.ColorRole.Ok;
            this.chkComplete.CheckInkRole = iFOUND.UI.ColorRole.OkInk;
            this.chkComplete.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chkComplete.Location = new System.Drawing.Point(17, 86);
            this.chkComplete.Name = "chkComplete";
            this.chkComplete.Size = new System.Drawing.Size(560, 24);
            this.chkComplete.TabIndex = 2;
            this.chkComplete.TextGap = 7;
            this.chkComplete.Text = "The owner looked at the item and says it is complete";
            //
            // lblNotes
            //
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblNotes.Location = new System.Drawing.Point(17, 117);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(120, 17);
            this.lblNotes.TabIndex = 3;
            this.lblNotes.Text = "Verification notes";
            //
            // lblNotesHint
            //
            this.lblNotesHint.AutoSize = true;
            this.lblNotesHint.Font = new System.Drawing.Font("Nunito Sans", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblNotesHint.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblNotesHint.Location = new System.Drawing.Point(139, 118);
            this.lblNotesHint.Name = "lblNotesHint";
            this.lblNotesHint.Size = new System.Drawing.Size(56, 17);
            this.lblNotesHint.TabIndex = 4;
            this.lblNotesHint.Text = "(optional)";
            //
            // txtBoxNotes
            //
            this.txtBoxNotes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBoxNotes.Font =new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxNotes.Location = new System.Drawing.Point(17, 140);
            this.txtBoxNotes.MaxLength = 500;
            this.txtBoxNotes.Multiline = true;
            this.txtBoxNotes.Name = "txtBoxNotes";
            this.txtBoxNotes.Padding = new System.Windows.Forms.Padding(9, 0, 12, 0);
            this.txtBoxNotes.Placeholder = "Anything worth noting, like how the owner proved it is theirs";
            this.txtBoxNotes.Size = new System.Drawing.Size(774, 56);
            this.txtBoxNotes.TabIndex = 5;
            //
            // lblSlipPreview
            //
            this.lblSlipPreview.AutoSize = true;
            this.lblSlipPreview.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSlipPreview.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblSlipPreview.Location = new System.Drawing.Point(846, 189);
            this.lblSlipPreview.Name = "lblSlipPreview";
            this.lblSlipPreview.Size = new System.Drawing.Size(128, 16);
            this.lblSlipPreview.TabIndex = 9;
            this.lblSlipPreview.Text = "Release slip preview";
            //
            // pnlSlip
            //
            this.pnlSlip.BackRole = iFOUND.UI.ColorRole.White;
            this.pnlSlip.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlSlip.Controls.Add(this.logoSlip);
            this.pnlSlip.Controls.Add(this.lblSlipBrand);
            this.pnlSlip.Controls.Add(this.lblSlipOffice);
            this.pnlSlip.Controls.Add(this.lblSlipNumber);
            this.pnlSlip.Controls.Add(this.lblSlipDate);
            this.pnlSlip.Controls.Add(this.pnlSlipRule);
            this.pnlSlip.Controls.Add(this.lblSlipItemCaption);
            this.pnlSlip.Controls.Add(this.lblSlipItem);
            this.pnlSlip.Controls.Add(this.lblSlipToCaption);
            this.pnlSlip.Controls.Add(this.lblSlipTo);
            this.pnlSlip.Controls.Add(this.lblSlipTicketCaption);
            this.pnlSlip.Controls.Add(this.lblSlipTicket);
            this.pnlSlip.Controls.Add(this.lblSlipByCaption);
            this.pnlSlip.Controls.Add(this.lblSlipBy);
            this.pnlSlip.Controls.Add(this.lblSlipConfirm);
            this.pnlSlip.Controls.Add(this.pnlOwnerSignLine);
            this.pnlSlip.Controls.Add(this.lblOwnerSign);
            this.pnlSlip.Controls.Add(this.pnlStaffSignLine);
            this.pnlSlip.Controls.Add(this.lblStaffSign);
            this.pnlSlip.CornerRadius = 2;
            this.pnlSlip.Location = new System.Drawing.Point(846, 211);
            this.pnlSlip.Name = "pnlSlip";
            this.pnlSlip.Size = new System.Drawing.Size(400, 270);
            this.pnlSlip.TabIndex = 10;
            //
            // logoSlip
            //
            this.logoSlip.LogoStyle = iFOUND.Controls.LogoStyle.PrintBlack;
            this.logoSlip.Location = new System.Drawing.Point(21, 19);
            this.logoSlip.Name = "logoSlip";
            this.logoSlip.Size = new System.Drawing.Size(34, 34);
            this.logoSlip.TabIndex = 0;
            //
            // lblSlipBrand
            //
            this.lblSlipBrand.AutoSize = true;
            this.lblSlipBrand.Font = new System.Drawing.Font("Rubik ExtraBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSlipBrand.ForeRole = iFOUND.UI.ColorRole.Black;
            this.lblSlipBrand.Location = new System.Drawing.Point(65, 17);
            this.lblSlipBrand.Name = "lblSlipBrand";
            this.lblSlipBrand.Size = new System.Drawing.Size(172, 19);
            this.lblSlipBrand.TabIndex = 1;
            this.lblSlipBrand.Text = "iFOUND · Release Slip";
            //
            // lblSlipOffice
            //
            this.lblSlipOffice.AutoSize = true;
            this.lblSlipOffice.Font = new System.Drawing.Font("Nunito Sans", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSlipOffice.ForeRole = iFOUND.UI.ColorRole.Black;
            this.lblSlipOffice.Location = new System.Drawing.Point(65, 37);
            this.lblSlipOffice.Name = "lblSlipOffice";
            this.lblSlipOffice.Size = new System.Drawing.Size(126, 17);
            this.lblSlipOffice.TabIndex = 2;
            this.lblSlipOffice.Text = "STI Lost & Found Office";
            //
            // lblSlipNumber
            //
            this.lblSlipNumber.Font = new System.Drawing.Font("Rubik SemiBold", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSlipNumber.ForeRole = iFOUND.UI.ColorRole.Black;
            this.lblSlipNumber.Location = new System.Drawing.Point(270, 18);
            this.lblSlipNumber.Name = "lblSlipNumber";
            this.lblSlipNumber.Size = new System.Drawing.Size(110, 17);
            this.lblSlipNumber.TabIndex = 3;
            this.lblSlipNumber.Text = "RS-2026-0021";
            this.lblSlipNumber.TextAlign = System.Drawing.ContentAlignment.TopRight;
            //
            // lblSlipDate
            //
            this.lblSlipDate.Font = new System.Drawing.Font("Nunito Sans", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSlipDate.ForeRole = iFOUND.UI.ColorRole.Black;
            this.lblSlipDate.Location = new System.Drawing.Point(250, 33);
            this.lblSlipDate.Name = "lblSlipDate";
            this.lblSlipDate.Size = new System.Drawing.Size(130, 17);
            this.lblSlipDate.TabIndex = 4;
            this.lblSlipDate.Text = "Dec 2, 2026 2:15 PM";
            this.lblSlipDate.TextAlign = System.Drawing.ContentAlignment.TopRight;
            //
            // pnlSlipRule
            //
            this.pnlSlipRule.BackRole = iFOUND.UI.ColorRole.Black;
            this.pnlSlipRule.Location = new System.Drawing.Point(21, 63);
            this.pnlSlipRule.Name = "pnlSlipRule";
            this.pnlSlipRule.Size = new System.Drawing.Size(358, 2);
            this.pnlSlipRule.TabIndex = 5;
            //
            // lblSlipItemCaption
            //
            this.lblSlipItemCaption.AutoSize = true;
            this.lblSlipItemCaption.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSlipItemCaption.ForeRole = iFOUND.UI.ColorRole.Black;
            this.lblSlipItemCaption.Location = new System.Drawing.Point(21, 77);
            this.lblSlipItemCaption.Name = "lblSlipItemCaption";
            this.lblSlipItemCaption.Size = new System.Drawing.Size(30, 18);
            this.lblSlipItemCaption.TabIndex = 6;
            this.lblSlipItemCaption.Text = "Item";
            //
            // lblSlipItem
            //
            this.lblSlipItem.AutoEllipsis = true;
            this.lblSlipItem.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblSlipItem.ForeRole = iFOUND.UI.ColorRole.Black;
            this.lblSlipItem.Location = new System.Drawing.Point(123, 77);
            this.lblSlipItem.Name = "lblSlipItem";
            this.lblSlipItem.Size = new System.Drawing.Size(257, 18);
            this.lblSlipItem.TabIndex = 7;
            this.lblSlipItem.Text = "Casio fx-991ES Plus (LF-0141)";
            //
            // lblSlipToCaption
            //
            this.lblSlipToCaption.AutoSize = true;
            this.lblSlipToCaption.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSlipToCaption.ForeRole = iFOUND.UI.ColorRole.Black;
            this.lblSlipToCaption.Location = new System.Drawing.Point(21, 101);
            this.lblSlipToCaption.Name = "lblSlipToCaption";
            this.lblSlipToCaption.Size = new System.Drawing.Size(52, 18);
            this.lblSlipToCaption.TabIndex = 8;
            this.lblSlipToCaption.Text = "Given to";
            //
            // lblSlipTo
            //
            this.lblSlipTo.AutoEllipsis = true;
            this.lblSlipTo.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblSlipTo.ForeRole = iFOUND.UI.ColorRole.Black;
            this.lblSlipTo.Location = new System.Drawing.Point(123, 101);
            this.lblSlipTo.Name = "lblSlipTo";
            this.lblSlipTo.Size = new System.Drawing.Size(257, 18);
            this.lblSlipTo.TabIndex = 9;
            this.lblSlipTo.Text = "Ana Lopez, 02000187654";
            //
            // lblSlipTicketCaption
            //
            this.lblSlipTicketCaption.AutoSize = true;
            this.lblSlipTicketCaption.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSlipTicketCaption.ForeRole = iFOUND.UI.ColorRole.Black;
            this.lblSlipTicketCaption.Location = new System.Drawing.Point(21, 125);
            this.lblSlipTicketCaption.Name = "lblSlipTicketCaption";
            this.lblSlipTicketCaption.Size = new System.Drawing.Size(72, 18);
            this.lblSlipTicketCaption.TabIndex = 10;
            this.lblSlipTicketCaption.Text = "Claim ticket";
            //
            // lblSlipTicket
            //
            this.lblSlipTicket.AutoEllipsis = true;
            this.lblSlipTicket.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblSlipTicket.ForeRole = iFOUND.UI.ColorRole.Black;
            this.lblSlipTicket.Location = new System.Drawing.Point(123, 125);
            this.lblSlipTicket.Name = "lblSlipTicket";
            this.lblSlipTicket.Size = new System.Drawing.Size(257, 18);
            this.lblSlipTicket.TabIndex = 11;
            this.lblSlipTicket.Text = "CT-2026-0031";
            //
            // lblSlipByCaption
            //
            this.lblSlipByCaption.AutoSize = true;
            this.lblSlipByCaption.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSlipByCaption.ForeRole = iFOUND.UI.ColorRole.Black;
            this.lblSlipByCaption.Location = new System.Drawing.Point(21, 149);
            this.lblSlipByCaption.Name = "lblSlipByCaption";
            this.lblSlipByCaption.Size = new System.Drawing.Size(55, 18);
            this.lblSlipByCaption.TabIndex = 12;
            this.lblSlipByCaption.Text = "Given by";
            //
            // lblSlipBy
            //
            this.lblSlipBy.AutoEllipsis = true;
            this.lblSlipBy.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblSlipBy.ForeRole = iFOUND.UI.ColorRole.Black;
            this.lblSlipBy.Location = new System.Drawing.Point(123, 149);
            this.lblSlipBy.Name = "lblSlipBy";
            this.lblSlipBy.Size = new System.Drawing.Size(257, 18);
            this.lblSlipBy.TabIndex = 13;
            this.lblSlipBy.Text = "M. Santos";
            //
            // lblSlipConfirm
            //
            this.lblSlipConfirm.AutoSize = true;
            this.lblSlipConfirm.Font = new System.Drawing.Font("Nunito Sans", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSlipConfirm.ForeRole = iFOUND.UI.ColorRole.Black;
            this.lblSlipConfirm.Location = new System.Drawing.Point(21, 179);
            this.lblSlipConfirm.Name = "lblSlipConfirm";
            this.lblSlipConfirm.Size = new System.Drawing.Size(242, 17);
            this.lblSlipConfirm.TabIndex = 14;
            this.lblSlipConfirm.Text = "I received this item and confirm it is mine.";
            //
            // pnlOwnerSignLine
            //
            this.pnlOwnerSignLine.BackRole = iFOUND.UI.ColorRole.Black;
            this.pnlOwnerSignLine.Location = new System.Drawing.Point(21, 230);
            this.pnlOwnerSignLine.Name = "pnlOwnerSignLine";
            this.pnlOwnerSignLine.Size = new System.Drawing.Size(170, 1);
            this.pnlOwnerSignLine.TabIndex = 15;
            //
            // lblOwnerSign
            //
            this.lblOwnerSign.AutoSize = true;
            this.lblOwnerSign.Font = new System.Drawing.Font("Nunito Sans", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblOwnerSign.ForeRole = iFOUND.UI.ColorRole.Black;
            this.lblOwnerSign.Location = new System.Drawing.Point(21, 235);
            this.lblOwnerSign.Name = "lblOwnerSign";
            this.lblOwnerSign.Size = new System.Drawing.Size(99, 17);
            this.lblOwnerSign.TabIndex = 16;
            this.lblOwnerSign.Text = "Owner’s signature";
            //
            // pnlStaffSignLine
            //
            this.pnlStaffSignLine.BackRole = iFOUND.UI.ColorRole.Black;
            this.pnlStaffSignLine.Location = new System.Drawing.Point(209, 230);
            this.pnlStaffSignLine.Name = "pnlStaffSignLine";
            this.pnlStaffSignLine.Size = new System.Drawing.Size(170, 1);
            this.pnlStaffSignLine.TabIndex = 17;
            //
            // lblStaffSign
            //
            this.lblStaffSign.AutoSize = true;
            this.lblStaffSign.Font = new System.Drawing.Font("Nunito Sans", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblStaffSign.ForeRole = iFOUND.UI.ColorRole.Black;
            this.lblStaffSign.Location = new System.Drawing.Point(209, 235);
            this.lblStaffSign.Name = "lblStaffSign";
            this.lblStaffSign.Size = new System.Drawing.Size(86, 17);
            this.lblStaffSign.TabIndex = 18;
            this.lblStaffSign.Text = "Staff signature";
            //
            // pnlFooterLine
            //
            this.pnlFooterLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlFooterLine.Location = new System.Drawing.Point(24, 697);
            this.pnlFooterLine.Name = "pnlFooterLine";
            this.pnlFooterLine.Size = new System.Drawing.Size(1222, 1);
            this.pnlFooterLine.TabIndex = 11;
            //
            // btnOverride
            //
            this.btnOverride.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnOverride.Icon = iFOUND.UI.FaIcon.TriangleExclamation;
            this.btnOverride.Kind = iFOUND.Controls.ButtonKind.Decline;
            this.btnOverride.Location = new System.Drawing.Point(24, 710);
            this.btnOverride.Name = "btnOverride";
            this.btnOverride.Size = new System.Drawing.Size(232, 42);
            this.btnOverride.TabIndex = 12;
            this.btnOverride.Text = "Give back without a claim";
            this.btnOverride.Visible = false;
            this.btnOverride.Click += new System.EventHandler(this.btnOverride_Click);
            //
            // btnCancel
            //
            this.btnCancel.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnCancel.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnCancel.Location = new System.Drawing.Point(934, 710);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 42);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // btnGiveBack
            //
            this.btnGiveBack.Icon = iFOUND.UI.FaIcon.HandHoldingHeart;
            this.btnGiveBack.Kind = iFOUND.Controls.ButtonKind.Approve;
            this.btnGiveBack.Location = new System.Drawing.Point(1024, 710);
            this.btnGiveBack.Name = "btnGiveBack";
            this.btnGiveBack.Size = new System.Drawing.Size(222, 42);
            this.btnGiveBack.TabIndex = 14;
            this.btnGiveBack.Text = "Give back and print slip";
            this.btnGiveBack.Click += new System.EventHandler(this.btnGiveBack_Click);
            //
            // printSlipDocument
            //
            this.printSlipDocument.DocumentName = "iFOUND release slip";
            this.printSlipDocument.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printSlipDocument_PrintPage);
            //
            // GiveBackForm
            //
            this.ClientSize = new System.Drawing.Size(1270, 768);
            this.Controls.Add(this.lblContext);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblTicket);
            this.Controls.Add(this.txtBoxTicket);
            this.Controls.Add(this.btnFind);
            this.Controls.Add(this.btnWalkIn);
            this.Controls.Add(this.pnlBanner);
            this.Controls.Add(this.pnlWho);
            this.Controls.Add(this.grpChecks);
            this.Controls.Add(this.lblSlipPreview);
            this.Controls.Add(this.pnlSlip);
            this.Controls.Add(this.pnlFooterLine);
            this.Controls.Add(this.btnOverride);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnGiveBack);
            this.Name = "GiveBackForm";
            this.Text = "Give an item back";
            this.pnlBanner.ResumeLayout(false);
            this.pnlWho.ResumeLayout(false);
            this.pnlWho.PerformLayout();
            this.grpChecks.ResumeLayout(false);
            this.grpChecks.PerformLayout();
            this.pnlSlip.ResumeLayout(false);
            this.pnlSlip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.ThemedLabel lblContext;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.ThemedLabel lblTicket;
        private iFOUND.Controls.InputBox txtBoxTicket;
        private iFOUND.Controls.ActionButton btnFind;
        private iFOUND.Controls.ActionButton btnWalkIn;
        private iFOUND.Controls.ThemedPanel pnlBanner;
        private iFOUND.Controls.IconBox iconBanner;
        private iFOUND.Controls.MarkupLabel lblBanner;
        private iFOUND.Controls.ThemedPanel pnlWho;
        private iFOUND.Controls.ThemedLabel lblWhoTitle;
        private iFOUND.Controls.ThemedLabel lblIDNumber;
        private iFOUND.Controls.InputBox txtBoxIDNumber;
        private iFOUND.Controls.ThemedLabel lblFullName;
        private iFOUND.Controls.InputBox txtBoxFullName;
        private iFOUND.Controls.ThemedLabel lblContact;
        private iFOUND.Controls.InputBox txtBoxContact;
        private iFOUND.Controls.ThemedLabel lblCourse;
        private iFOUND.Controls.ThemedComboBox cboCourse;
        private iFOUND.Controls.ThemedGroupBox grpChecks;
        private iFOUND.Controls.ThemedCheckBox chkID;
        private iFOUND.Controls.ThemedCheckBox chkSerial;
        private iFOUND.Controls.ThemedCheckBox chkComplete;
        private iFOUND.Controls.ThemedLabel lblNotes;
        private iFOUND.Controls.ThemedLabel lblNotesHint;
        private iFOUND.Controls.InputBox txtBoxNotes;
        private iFOUND.Controls.ThemedLabel lblSlipPreview;
        private iFOUND.Controls.ThemedPanel pnlSlip;
        private iFOUND.Controls.LogoMark logoSlip;
        private iFOUND.Controls.ThemedLabel lblSlipBrand;
        private iFOUND.Controls.ThemedLabel lblSlipOffice;
        private iFOUND.Controls.ThemedLabel lblSlipNumber;
        private iFOUND.Controls.ThemedLabel lblSlipDate;
        private iFOUND.Controls.ThemedPanel pnlSlipRule;
        private iFOUND.Controls.ThemedLabel lblSlipItemCaption;
        private iFOUND.Controls.ThemedLabel lblSlipItem;
        private iFOUND.Controls.ThemedLabel lblSlipToCaption;
        private iFOUND.Controls.ThemedLabel lblSlipTo;
        private iFOUND.Controls.ThemedLabel lblSlipTicketCaption;
        private iFOUND.Controls.ThemedLabel lblSlipTicket;
        private iFOUND.Controls.ThemedLabel lblSlipByCaption;
        private iFOUND.Controls.ThemedLabel lblSlipBy;
        private iFOUND.Controls.ThemedLabel lblSlipConfirm;
        private iFOUND.Controls.ThemedPanel pnlOwnerSignLine;
        private iFOUND.Controls.ThemedLabel lblOwnerSign;
        private iFOUND.Controls.ThemedPanel pnlStaffSignLine;
        private iFOUND.Controls.ThemedLabel lblStaffSign;
        private iFOUND.Controls.ThemedPanel pnlFooterLine;
        private iFOUND.Controls.ActionButton btnOverride;
        private iFOUND.Controls.ActionButton btnCancel;
        private iFOUND.Controls.ActionButton btnGiveBack;
        private System.Drawing.Printing.PrintDocument printSlipDocument;
    }
}
