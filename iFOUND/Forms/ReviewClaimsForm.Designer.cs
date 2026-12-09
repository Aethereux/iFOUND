namespace iFOUND
{
    partial class ReviewClaimsForm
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
            this.pnlQueue = new iFOUND.Controls.ThemedPanel();
            this.lblContext = new iFOUND.Controls.ThemedLabel();
            this.lblTitle = new iFOUND.Controls.ThemedLabel();
            this.txtBoxSearch = new iFOUND.Controls.InputBox();
            this.chipWaiting = new iFOUND.Controls.Chip();
            this.chipApproved = new iFOUND.Controls.Chip();
            this.chipDeclined = new iFOUND.Controls.Chip();
            this.lblHint = new iFOUND.Controls.ThemedLabel();
            this.pnlQueueTopLine = new iFOUND.Controls.ThemedPanel();
            this.pnlQueueClip = new iFOUND.Controls.ThemedPanel();
            this.pnlQueueList = new iFOUND.Controls.ThemedPanel();
            this.pnlQueueBottomLine = new iFOUND.Controls.ThemedPanel();
            this.lblQueueFooter = new iFOUND.Controls.ThemedLabel();
            this.pnlDetail = new iFOUND.Controls.ThemedPanel();
            this.lblClaimContext = new iFOUND.Controls.ThemedLabel();
            this.lblClaimTitle = new iFOUND.Controls.ThemedLabel();
            this.tagClaimStatus = new iFOUND.Controls.StatusTag();
            this.pnlBanner = new iFOUND.Controls.ThemedPanel();
            this.icoBanner = new iFOUND.Controls.IconBox();
            this.lblBanner = new iFOUND.Controls.ThemedLabel();
            this.btnCompare = new iFOUND.Controls.ActionButton();
            this.pnlStudent = new iFOUND.Controls.ThemedPanel();
            this.icoStudent = new iFOUND.Controls.IconBox();
            this.lblStudentHead = new iFOUND.Controls.ThemedLabel();
            this.lblStudentKey = new iFOUND.Controls.ThemedLabel();
            this.lblStudent = new iFOUND.Controls.ThemedLabel();
            this.lblStudentNoKey = new iFOUND.Controls.ThemedLabel();
            this.lblStudentNo = new iFOUND.Controls.ThemedLabel();
            this.lblPhoneKey = new iFOUND.Controls.ThemedLabel();
            this.lblPhone = new iFOUND.Controls.ThemedLabel();
            this.lblHowKey = new iFOUND.Controls.ThemedLabel();
            this.lblHow = new iFOUND.Controls.ThemedLabel();
            this.pnlOnFile = new iFOUND.Controls.ThemedPanel();
            this.icoOnFile = new iFOUND.Controls.IconBox();
            this.lblOnFileHead = new iFOUND.Controls.ThemedLabel();
            this.lblStaffOnly = new iFOUND.Controls.ThemedLabel();
            this.lblItemKey = new iFOUND.Controls.ThemedLabel();
            this.lblItemValue = new iFOUND.Controls.ThemedLabel();
            this.lblKeptInKey = new iFOUND.Controls.ThemedLabel();
            this.lblKeptIn = new iFOUND.Controls.ThemedLabel();
            this.lblFoundAtKey = new iFOUND.Controls.ThemedLabel();
            this.lblFoundAt = new iFOUND.Controls.ThemedLabel();
            this.lblHiddenKey = new iFOUND.Controls.ThemedLabel();
            this.lblHidden = new iFOUND.Controls.ThemedLabel();
            this.grpChecks = new iFOUND.Controls.ThemedGroupBox();
            this.chkMarks = new iFOUND.Controls.ThemedCheckBox();
            this.icoMarksNote = new iFOUND.Controls.IconBox();
            this.lblMarksNote = new iFOUND.Controls.ThemedLabel();
            this.chkPlace = new iFOUND.Controls.ThemedCheckBox();
            this.chkDescription = new iFOUND.Controls.ThemedCheckBox();
            this.chkSchoolID = new iFOUND.Controls.ThemedCheckBox();
            this.lblMessage = new iFOUND.Controls.ThemedLabel();
            this.txtBoxMessage = new iFOUND.Controls.InputBox();
            this.pnlFooterLine = new iFOUND.Controls.ThemedPanel();
            this.lblFooterHint = new iFOUND.Controls.ThemedLabel();
            this.btnDecline = new iFOUND.Controls.ActionButton();
            this.btnAskProof = new iFOUND.Controls.ActionButton();
            this.btnApprove = new iFOUND.Controls.ActionButton();
            this.emptyClaims = new iFOUND.Controls.EmptyState();
            this.pnlQueue.SuspendLayout();
            this.pnlQueueClip.SuspendLayout();
            this.pnlDetail.SuspendLayout();
            this.pnlBanner.SuspendLayout();
            this.pnlStudent.SuspendLayout();
            this.pnlOnFile.SuspendLayout();
            this.grpChecks.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlQueue
            //
            this.pnlQueue.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlQueue.BorderSides = iFOUND.Controls.BorderSides.Right;
            this.pnlQueue.Controls.Add(this.lblQueueFooter);
            this.pnlQueue.Controls.Add(this.pnlQueueBottomLine);
            this.pnlQueue.Controls.Add(this.pnlQueueClip);
            this.pnlQueue.Controls.Add(this.pnlQueueTopLine);
            this.pnlQueue.Controls.Add(this.lblHint);
            this.pnlQueue.Controls.Add(this.chipDeclined);
            this.pnlQueue.Controls.Add(this.chipApproved);
            this.pnlQueue.Controls.Add(this.chipWaiting);
            this.pnlQueue.Controls.Add(this.txtBoxSearch);
            this.pnlQueue.Controls.Add(this.lblTitle);
            this.pnlQueue.Controls.Add(this.lblContext);
            this.pnlQueue.Location = new System.Drawing.Point(0, 0);
            this.pnlQueue.Name = "pnlQueue";
            this.pnlQueue.Size = new System.Drawing.Size(340, 768);
            this.pnlQueue.TabIndex = 0;
            //
            // lblContext
            //
            this.lblContext.AutoSize = true;
            this.lblContext.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblContext.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblContext.Location = new System.Drawing.Point(16, 19);
            this.lblContext.Name = "lblContext";
            this.lblContext.Size = new System.Drawing.Size(92, 19);
            this.lblContext.TabIndex = 0;
            this.lblContext.Text = "Admin · Claims";
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Rubik SemiBold", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.Location = new System.Drawing.Point(16, 37);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(192, 29);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Claims to review";
            //
            // txtBoxSearch
            //
            this.txtBoxSearch.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxSearch.Icon = iFOUND.UI.FaIcon.MagnifyingGlass;
            this.txtBoxSearch.Location = new System.Drawing.Point(16, 81);
            this.txtBoxSearch.MaxLength = 100;
            this.txtBoxSearch.Name = "txtBoxSearch";
            this.txtBoxSearch.Placeholder = "Search by name, item, or claim number";
            this.txtBoxSearch.Size = new System.Drawing.Size(307, 40);
            this.txtBoxSearch.TabIndex = 2;
            this.txtBoxSearch.TextChanged += new System.EventHandler(this.txtBoxSearch_TextChanged);
            //
            // chipWaiting
            //
            this.chipWaiting.BoldWhenSelected = true;
            this.chipWaiting.CountText = "5";
            this.chipWaiting.GroupName = "show";
            this.chipWaiting.Location = new System.Drawing.Point(16, 133);
            this.chipWaiting.Name = "chipWaiting";
            this.chipWaiting.Selected = true;
            this.chipWaiting.Size = new System.Drawing.Size(98, 36);
            this.chipWaiting.TabIndex = 3;
            this.chipWaiting.Text = "Waiting";
            this.chipWaiting.SelectedChanged += new System.EventHandler(this.chipShow_SelectedChanged);
            //
            // chipApproved
            //
            this.chipApproved.BoldWhenSelected = true;
            this.chipApproved.GroupName = "show";
            this.chipApproved.Location = new System.Drawing.Point(120, 133);
            this.chipApproved.Name = "chipApproved";
            this.chipApproved.Size = new System.Drawing.Size(99, 36);
            this.chipApproved.TabIndex = 4;
            this.chipApproved.Text = "Approved";
            this.chipApproved.SelectedChanged += new System.EventHandler(this.chipShow_SelectedChanged);
            //
            // chipDeclined
            //
            this.chipDeclined.BoldWhenSelected = true;
            this.chipDeclined.GroupName = "show";
            this.chipDeclined.Location = new System.Drawing.Point(225, 133);
            this.chipDeclined.Name = "chipDeclined";
            this.chipDeclined.Size = new System.Drawing.Size(98, 36);
            this.chipDeclined.TabIndex = 5;
            this.chipDeclined.Text = "Declined";
            this.chipDeclined.SelectedChanged += new System.EventHandler(this.chipShow_SelectedChanged);
            //
            // lblHint
            //
            this.lblHint.AutoSize = true;
            this.lblHint.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHint.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblHint.Location = new System.Drawing.Point(16, 181);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(303, 18);
            this.lblHint.TabIndex = 6;
            this.lblHint.Text = "Oldest first. Yellow means waiting more than a day.";
            //
            // pnlQueueTopLine
            //
            this.pnlQueueTopLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlQueueTopLine.Location = new System.Drawing.Point(0, 213);
            this.pnlQueueTopLine.Name = "pnlQueueTopLine";
            this.pnlQueueTopLine.Size = new System.Drawing.Size(339, 1);
            this.pnlQueueTopLine.TabIndex = 7;
            //
            // pnlQueueClip
            //
            this.pnlQueueClip.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlQueueClip.Controls.Add(this.pnlQueueList);
            this.pnlQueueClip.Location = new System.Drawing.Point(0, 214);
            this.pnlQueueClip.Name = "pnlQueueClip";
            this.pnlQueueClip.Size = new System.Drawing.Size(339, 511);
            this.pnlQueueClip.TabIndex = 8;
            //
            // pnlQueueList
            //
            this.pnlQueueList.Location = new System.Drawing.Point(0, 0);
            this.pnlQueueList.Name = "pnlQueueList";
            this.pnlQueueList.Size = new System.Drawing.Size(339, 511);
            this.pnlQueueList.TabIndex = 0;
            //
            // pnlQueueBottomLine
            //
            this.pnlQueueBottomLine.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlQueueBottomLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlQueueBottomLine.Location = new System.Drawing.Point(0, 725);
            this.pnlQueueBottomLine.Name = "pnlQueueBottomLine";
            this.pnlQueueBottomLine.Size = new System.Drawing.Size(339, 1);
            this.pnlQueueBottomLine.TabIndex = 9;
            //
            // lblQueueFooter
            //
            this.lblQueueFooter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblQueueFooter.AutoSize = true;
            this.lblQueueFooter.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblQueueFooter.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblQueueFooter.Location = new System.Drawing.Point(16, 738);
            this.lblQueueFooter.Name = "lblQueueFooter";
            this.lblQueueFooter.Size = new System.Drawing.Size(113, 18);
            this.lblQueueFooter.TabIndex = 10;
            this.lblQueueFooter.Text = "5 claims on 4 items";
            //
            // pnlDetail
            //
            this.pnlDetail.BackRole = iFOUND.UI.ColorRole.Bg;
            this.pnlDetail.Controls.Add(this.btnApprove);
            this.pnlDetail.Controls.Add(this.btnAskProof);
            this.pnlDetail.Controls.Add(this.btnDecline);
            this.pnlDetail.Controls.Add(this.lblFooterHint);
            this.pnlDetail.Controls.Add(this.pnlFooterLine);
            this.pnlDetail.Controls.Add(this.txtBoxMessage);
            this.pnlDetail.Controls.Add(this.lblMessage);
            this.pnlDetail.Controls.Add(this.grpChecks);
            this.pnlDetail.Controls.Add(this.pnlOnFile);
            this.pnlDetail.Controls.Add(this.pnlStudent);
            this.pnlDetail.Controls.Add(this.pnlBanner);
            this.pnlDetail.Controls.Add(this.tagClaimStatus);
            this.pnlDetail.Controls.Add(this.lblClaimTitle);
            this.pnlDetail.Controls.Add(this.lblClaimContext);
            this.pnlDetail.Location = new System.Drawing.Point(340, 0);
            this.pnlDetail.Name = "pnlDetail";
            this.pnlDetail.Size = new System.Drawing.Size(930, 768);
            this.pnlDetail.TabIndex = 1;
            //
            // lblClaimContext
            //
            this.lblClaimContext.AutoSize = true;
            this.lblClaimContext.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblClaimContext.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblClaimContext.Location = new System.Drawing.Point(24, 19);
            this.lblClaimContext.Name = "lblClaimContext";
            this.lblClaimContext.Size = new System.Drawing.Size(281, 19);
            this.lblClaimContext.TabIndex = 0;
            this.lblClaimContext.Text = "Claim CL-2026-0030 · sent Nov 29, 10:05 AM";
            //
            // lblClaimTitle
            //
            this.lblClaimTitle.AutoEllipsis = true;
            this.lblClaimTitle.Font = new System.Drawing.Font("Rubik SemiBold", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblClaimTitle.Location = new System.Drawing.Point(24, 39);
            this.lblClaimTitle.Name = "lblClaimTitle";
            this.lblClaimTitle.Size = new System.Drawing.Size(740, 28);
            this.lblClaimTitle.TabIndex = 1;
            this.lblClaimTitle.Text = "Joel Ramos says the Black JanSport backpack is theirs";
            //
            // tagClaimStatus
            //
            this.tagClaimStatus.Location = new System.Drawing.Point(778, 20);
            this.tagClaimStatus.Name = "tagClaimStatus";
            this.tagClaimStatus.Size = new System.Drawing.Size(128, 20);
            this.tagClaimStatus.Status = iFOUND.Controls.TagStatus.UnderReview;
            this.tagClaimStatus.TabIndex = 2;
            this.tagClaimStatus.Text = "Claim under review";
            //
            // pnlBanner
            //
            this.pnlBanner.BackRole = iFOUND.UI.ColorRole.Yellow;
            this.pnlBanner.Controls.Add(this.btnCompare);
            this.pnlBanner.Controls.Add(this.lblBanner);
            this.pnlBanner.Controls.Add(this.icoBanner);
            this.pnlBanner.CornerRadius = 4;
            this.pnlBanner.Location = new System.Drawing.Point(24, 82);
            this.pnlBanner.Name = "pnlBanner";
            this.pnlBanner.Size = new System.Drawing.Size(882, 52);
            this.pnlBanner.TabIndex = 3;
            //
            // icoBanner
            //
            this.icoBanner.ForeRole = iFOUND.UI.ColorRole.YellowInk;
            this.icoBanner.Icon = iFOUND.UI.FaIcon.UserGroup;
            this.icoBanner.IconSize = 15F;
            this.icoBanner.Location = new System.Drawing.Point(14, 18);
            this.icoBanner.Name = "icoBanner";
            this.icoBanner.Size = new System.Drawing.Size(20, 20);
            this.icoBanner.TabIndex = 0;
            //
            // lblBanner
            //
            this.lblBanner.AutoEllipsis = true;
            this.lblBanner.Font = new System.Drawing.Font("Rubik SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblBanner.ForeRole = iFOUND.UI.ColorRole.YellowInk;
            this.lblBanner.Location = new System.Drawing.Point(45, 16);
            this.lblBanner.Name = "lblBanner";
            this.lblBanner.Size = new System.Drawing.Size(663, 17);
            this.lblBanner.TabIndex = 1;
            this.lblBanner.Text = "2 people say this item is theirs: Joel Ramos and Mark Tan. Compare both before approving.";
            //
            // btnCompare
            //
            this.btnCompare.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnCompare.Icon = iFOUND.UI.FaIcon.TableColumns;
            this.btnCompare.IconSize = 13.5F;
            this.btnCompare.Kind = iFOUND.Controls.ButtonKind.OnYellow;
            this.btnCompare.Location = new System.Drawing.Point(720, 8);
            this.btnCompare.Name = "btnCompare";
            this.btnCompare.Size = new System.Drawing.Size(154, 36);
            this.btnCompare.TabIndex = 2;
            this.btnCompare.Text = "Compare claims";
            this.btnCompare.Click += new System.EventHandler(this.btnCompare_Click);
            //
            // pnlStudent
            //
            this.pnlStudent.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlStudent.Controls.Add(this.lblHow);
            this.pnlStudent.Controls.Add(this.lblHowKey);
            this.pnlStudent.Controls.Add(this.lblPhone);
            this.pnlStudent.Controls.Add(this.lblPhoneKey);
            this.pnlStudent.Controls.Add(this.lblStudentNo);
            this.pnlStudent.Controls.Add(this.lblStudentNoKey);
            this.pnlStudent.Controls.Add(this.lblStudent);
            this.pnlStudent.Controls.Add(this.lblStudentKey);
            this.pnlStudent.Controls.Add(this.lblStudentHead);
            this.pnlStudent.Controls.Add(this.icoStudent);
            this.pnlStudent.CornerRadius = 4;
            this.pnlStudent.Location = new System.Drawing.Point(24, 148);
            this.pnlStudent.Name = "pnlStudent";
            this.pnlStudent.Size = new System.Drawing.Size(434, 194);
            this.pnlStudent.TabIndex = 4;
            //
            // icoStudent
            //
            this.icoStudent.ForeRole = iFOUND.UI.ColorRole.Link;
            this.icoStudent.Icon = iFOUND.UI.FaIcon.Comment;
            this.icoStudent.Location = new System.Drawing.Point(17, 17);
            this.icoStudent.Name = "icoStudent";
            this.icoStudent.Size = new System.Drawing.Size(18, 19);
            this.icoStudent.TabIndex = 0;
            //
            // lblStudentHead
            //
            this.lblStudentHead.AutoSize = true;
            this.lblStudentHead.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblStudentHead.Location = new System.Drawing.Point(41, 17);
            this.lblStudentHead.Name = "lblStudentHead";
            this.lblStudentHead.Size = new System.Drawing.Size(175, 19);
            this.lblStudentHead.TabIndex = 1;
            this.lblStudentHead.Text = "What the student says";
            //
            // lblStudentKey
            //
            this.lblStudentKey.AutoSize = true;
            this.lblStudentKey.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblStudentKey.Location = new System.Drawing.Point(16, 43);
            this.lblStudentKey.Name = "lblStudentKey";
            this.lblStudentKey.Size = new System.Drawing.Size(52, 19);
            this.lblStudentKey.TabIndex = 2;
            this.lblStudentKey.Text = "Student";
            //
            // lblStudent
            //
            this.lblStudent.AutoEllipsis = true;
            this.lblStudent.Location = new System.Drawing.Point(146, 43);
            this.lblStudent.Name = "lblStudent";
            this.lblStudent.Size = new System.Drawing.Size(272, 19);
            this.lblStudent.TabIndex = 3;
            this.lblStudent.Text = "Joel Ramos · BS Information Technology";
            //
            // lblStudentNoKey
            //
            this.lblStudentNoKey.AutoSize = true;
            this.lblStudentNoKey.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblStudentNoKey.Location = new System.Drawing.Point(16, 69);
            this.lblStudentNoKey.Name = "lblStudentNoKey";
            this.lblStudentNoKey.Size = new System.Drawing.Size(76, 19);
            this.lblStudentNoKey.TabIndex = 4;
            this.lblStudentNoKey.Text = "Student no.";
            //
            // lblStudentNo
            //
            this.lblStudentNo.AutoEllipsis = true;
            this.lblStudentNo.Location = new System.Drawing.Point(146, 69);
            this.lblStudentNo.Name = "lblStudentNo";
            this.lblStudentNo.Size = new System.Drawing.Size(272, 19);
            this.lblStudentNo.TabIndex = 5;
            this.lblStudentNo.Text = "02000179985";
            //
            // lblPhoneKey
            //
            this.lblPhoneKey.AutoSize = true;
            this.lblPhoneKey.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblPhoneKey.Location = new System.Drawing.Point(16, 95);
            this.lblPhoneKey.Name = "lblPhoneKey";
            this.lblPhoneKey.Size = new System.Drawing.Size(44, 19);
            this.lblPhoneKey.TabIndex = 6;
            this.lblPhoneKey.Text = "Phone";
            //
            // lblPhone
            //
            this.lblPhone.AutoEllipsis = true;
            this.lblPhone.Location = new System.Drawing.Point(146, 95);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(272, 19);
            this.lblPhone.TabIndex = 7;
            this.lblPhone.Text = "09696470133";
            //
            // lblHowKey
            //
            this.lblHowKey.AutoSize = true;
            this.lblHowKey.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblHowKey.Location = new System.Drawing.Point(16, 121);
            this.lblHowKey.Name = "lblHowKey";
            this.lblHowKey.Size = new System.Drawing.Size(124, 19);
            this.lblHowKey.TabIndex = 8;
            this.lblHowKey.Text = "Their description";
            //
            // lblHow
            //
            this.lblHow.Font = new System.Drawing.Font("Nunito Sans SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHow.Location = new System.Drawing.Point(146, 121);
            this.lblHow.Name = "lblHow";
            this.lblHow.Size = new System.Drawing.Size(272, 60);
            this.lblHow.TabIndex = 9;
            this.lblHow.Text = "“Black JanSport with my BSIT notebooks, bought last June”";
            //
            // pnlOnFile
            //
            this.pnlOnFile.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.pnlOnFile.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlOnFile.Controls.Add(this.lblHidden);
            this.pnlOnFile.Controls.Add(this.lblHiddenKey);
            this.pnlOnFile.Controls.Add(this.lblFoundAt);
            this.pnlOnFile.Controls.Add(this.lblFoundAtKey);
            this.pnlOnFile.Controls.Add(this.lblKeptIn);
            this.pnlOnFile.Controls.Add(this.lblKeptInKey);
            this.pnlOnFile.Controls.Add(this.lblItemValue);
            this.pnlOnFile.Controls.Add(this.lblItemKey);
            this.pnlOnFile.Controls.Add(this.lblStaffOnly);
            this.pnlOnFile.Controls.Add(this.lblOnFileHead);
            this.pnlOnFile.Controls.Add(this.icoOnFile);
            this.pnlOnFile.CornerRadius = 4;
            this.pnlOnFile.Location = new System.Drawing.Point(472, 148);
            this.pnlOnFile.Name = "pnlOnFile";
            this.pnlOnFile.Size = new System.Drawing.Size(434, 194);
            this.pnlOnFile.TabIndex = 5;
            //
            // icoOnFile
            //
            this.icoOnFile.Icon = iFOUND.UI.FaIcon.Lock;
            this.icoOnFile.Location = new System.Drawing.Point(17, 17);
            this.icoOnFile.Name = "icoOnFile";
            this.icoOnFile.Size = new System.Drawing.Size(16, 19);
            this.icoOnFile.TabIndex = 0;
            //
            // lblOnFileHead
            //
            this.lblOnFileHead.AutoSize = true;
            this.lblOnFileHead.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblOnFileHead.Location = new System.Drawing.Point(39, 17);
            this.lblOnFileHead.Name = "lblOnFileHead";
            this.lblOnFileHead.Size = new System.Drawing.Size(160, 19);
            this.lblOnFileHead.TabIndex = 1;
            this.lblOnFileHead.Text = "What we have on file";
            //
            // lblStaffOnly
            //
            this.lblStaffOnly.AutoSize = true;
            this.lblStaffOnly.Font = new System.Drawing.Font("Nunito Sans", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblStaffOnly.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblStaffOnly.Location = new System.Drawing.Point(205, 19);
            this.lblStaffOnly.Name = "lblStaffOnly";
            this.lblStaffOnly.Size = new System.Drawing.Size(128, 17);
            this.lblStaffOnly.TabIndex = 2;
            this.lblStaffOnly.Text = "(only staff can see this)";
            //
            // lblItemKey
            //
            this.lblItemKey.AutoSize = true;
            this.lblItemKey.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblItemKey.Location = new System.Drawing.Point(16, 43);
            this.lblItemKey.Name = "lblItemKey";
            this.lblItemKey.Size = new System.Drawing.Size(31, 19);
            this.lblItemKey.TabIndex = 3;
            this.lblItemKey.Text = "Item";
            //
            // lblItemValue
            //
            this.lblItemValue.AutoEllipsis = true;
            this.lblItemValue.Location = new System.Drawing.Point(146, 43);
            this.lblItemValue.Name = "lblItemValue";
            this.lblItemValue.Size = new System.Drawing.Size(272, 19);
            this.lblItemValue.TabIndex = 4;
            this.lblItemValue.Text = "LF-0139 · Black JanSport backpack";
            //
            // lblKeptInKey
            //
            this.lblKeptInKey.AutoSize = true;
            this.lblKeptInKey.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblKeptInKey.Location = new System.Drawing.Point(16, 69);
            this.lblKeptInKey.Name = "lblKeptInKey";
            this.lblKeptInKey.Size = new System.Drawing.Size(48, 19);
            this.lblKeptInKey.TabIndex = 5;
            this.lblKeptInKey.Text = "Kept in";
            //
            // lblKeptIn
            //
            this.lblKeptIn.AutoEllipsis = true;
            this.lblKeptIn.Location = new System.Drawing.Point(146, 69);
            this.lblKeptIn.Name = "lblKeptIn";
            this.lblKeptIn.Size = new System.Drawing.Size(272, 19);
            this.lblKeptIn.TabIndex = 6;
            this.lblKeptIn.Text = "Locker L-12";
            //
            // lblFoundAtKey
            //
            this.lblFoundAtKey.AutoSize = true;
            this.lblFoundAtKey.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblFoundAtKey.Location = new System.Drawing.Point(16, 95);
            this.lblFoundAtKey.Name = "lblFoundAtKey";
            this.lblFoundAtKey.Size = new System.Drawing.Size(58, 19);
            this.lblFoundAtKey.TabIndex = 7;
            this.lblFoundAtKey.Text = "Found at";
            //
            // lblFoundAt
            //
            this.lblFoundAt.AutoEllipsis = true;
            this.lblFoundAt.Location = new System.Drawing.Point(146, 95);
            this.lblFoundAt.Name = "lblFoundAt";
            this.lblFoundAt.Size = new System.Drawing.Size(272, 19);
            this.lblFoundAt.TabIndex = 8;
            this.lblFoundAt.Text = "Gym, Nov 21, 5:20 PM";
            //
            // lblHiddenKey
            //
            this.lblHiddenKey.AutoSize = true;
            this.lblHiddenKey.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblHiddenKey.Location = new System.Drawing.Point(16, 121);
            this.lblHiddenKey.Name = "lblHiddenKey";
            this.lblHiddenKey.Size = new System.Drawing.Size(88, 19);
            this.lblHiddenKey.TabIndex = 9;
            this.lblHiddenKey.Text = "Hidden marks";
            //
            // lblHidden
            //
            this.lblHidden.Font = new System.Drawing.Font("Nunito Sans SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHidden.Location = new System.Drawing.Point(146, 121);
            this.lblHidden.Name = "lblHidden";
            this.lblHidden.Size = new System.Drawing.Size(272, 60);
            this.lblHidden.TabIndex = 10;
            this.lblHidden.Text = "Cat keychain on the zipper. Notebooks labeled “M. Tan”. Blue pen in the front pocket.";
            //
            // grpChecks
            //
            this.grpChecks.Controls.Add(this.chkSchoolID);
            this.grpChecks.Controls.Add(this.chkDescription);
            this.grpChecks.Controls.Add(this.chkPlace);
            this.grpChecks.Controls.Add(this.lblMarksNote);
            this.grpChecks.Controls.Add(this.icoMarksNote);
            this.grpChecks.Controls.Add(this.chkMarks);
            this.grpChecks.Location = new System.Drawing.Point(24, 355);
            this.grpChecks.Name = "grpChecks";
            this.grpChecks.Size = new System.Drawing.Size(434, 192);
            this.grpChecks.TabIndex = 6;
            this.grpChecks.TabStop = false;
            this.grpChecks.Text = "Before approving, check that:";
            //
            // chkMarks
            //
            this.chkMarks.CheckedRole = iFOUND.UI.ColorRole.Ok;
            this.chkMarks.CheckInkRole = iFOUND.UI.ColorRole.OkInk;
            this.chkMarks.TextGap = 6;
            this.chkMarks.Location = new System.Drawing.Point(17, 28);
            this.chkMarks.Name = "chkMarks";
            this.chkMarks.Size = new System.Drawing.Size(250, 20);
            this.chkMarks.TabIndex = 0;
            this.chkMarks.Text = "The hidden marks match";
            //
            // icoMarksNote
            //
            this.icoMarksNote.ForeRole = iFOUND.UI.ColorRole.Bad;
            this.icoMarksNote.Icon = iFOUND.UI.FaIcon.CircleXmark;
            this.icoMarksNote.IconSize = 13F;
            this.icoMarksNote.Location = new System.Drawing.Point(44, 52);
            this.icoMarksNote.Name = "icoMarksNote";
            this.icoMarksNote.Size = new System.Drawing.Size(15, 17);
            this.icoMarksNote.TabIndex = 1;
            //
            // lblMarksNote
            //
            this.lblMarksNote.Font = new System.Drawing.Font("Nunito Sans SemiBold", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblMarksNote.ForeRole = iFOUND.UI.ColorRole.Bad;
            this.lblMarksNote.Location = new System.Drawing.Point(64, 51);
            this.lblMarksNote.Name = "lblMarksNote";
            this.lblMarksNote.Size = new System.Drawing.Size(353, 36);
            this.lblMarksNote.TabIndex = 2;
            this.lblMarksNote.Text = "Doesn’t match: no cat keychain or “M. Tan” notebooks mentioned.";
            //
            // chkPlace
            //
            this.chkPlace.CheckedRole = iFOUND.UI.ColorRole.Ok;
            this.chkPlace.CheckInkRole = iFOUND.UI.ColorRole.OkInk;
            this.chkPlace.TextGap = 6;
            this.chkPlace.Location = new System.Drawing.Point(17, 98);
            this.chkPlace.Name = "chkPlace";
            this.chkPlace.Size = new System.Drawing.Size(250, 20);
            this.chkPlace.TabIndex = 3;
            this.chkPlace.Text = "The place and date make sense";
            //
            // chkDescription
            //
            this.chkDescription.CheckedRole = iFOUND.UI.ColorRole.Ok;
            this.chkDescription.CheckInkRole = iFOUND.UI.ColorRole.OkInk;
            this.chkDescription.TextGap = 6;
            this.chkDescription.Location = new System.Drawing.Point(17, 128);
            this.chkDescription.Name = "chkDescription";
            this.chkDescription.Size = new System.Drawing.Size(400, 20);
            this.chkDescription.TabIndex = 4;
            this.chkDescription.Text = "The description matches the item found";
            //
            // chkSchoolID
            //
            this.chkSchoolID.CheckedRole = iFOUND.UI.ColorRole.Ok;
            this.chkSchoolID.CheckInkRole = iFOUND.UI.ColorRole.OkInk;
            this.chkSchoolID.TextGap = 6;
            this.chkSchoolID.Location = new System.Drawing.Point(17, 158);
            this.chkSchoolID.Name = "chkSchoolID";
            this.chkSchoolID.Size = new System.Drawing.Size(400, 20);
            this.chkSchoolID.TabIndex = 5;
            this.chkSchoolID.Text = "The student’s school ID was checked";
            //
            // lblMessage
            //
            this.lblMessage.AutoSize = true;
            this.lblMessage.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblMessage.Location = new System.Drawing.Point(472, 352);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(157, 17);
            this.lblMessage.TabIndex = 7;
            this.lblMessage.Text = "Message to the student";
            //
            // txtBoxMessage
            //
            this.txtBoxMessage.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxMessage.Location = new System.Drawing.Point(472, 379);
            this.txtBoxMessage.MaxLength = 500;
            this.txtBoxMessage.Multiline = true;
            this.txtBoxMessage.Name = "txtBoxMessage";
            this.txtBoxMessage.Placeholder = "Write a short note. The student sees this with your decision.";
            this.txtBoxMessage.Size = new System.Drawing.Size(434, 168);
            this.txtBoxMessage.TabIndex = 8;
            this.txtBoxMessage.TextChanged += new System.EventHandler(this.txtBoxMessage_TextChanged);
            //
            // pnlFooterLine
            //
            this.pnlFooterLine.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlFooterLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlFooterLine.Location = new System.Drawing.Point(24, 697);
            this.pnlFooterLine.Name = "pnlFooterLine";
            this.pnlFooterLine.Size = new System.Drawing.Size(882, 1);
            this.pnlFooterLine.TabIndex = 9;
            //
            // lblFooterHint
            //
            this.lblFooterHint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblFooterHint.Font =new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFooterHint.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblFooterHint.Location = new System.Drawing.Point(24, 712);
            this.lblFooterHint.Name = "lblFooterHint";
            this.lblFooterHint.Size = new System.Drawing.Size(370, 38);
            this.lblFooterHint.TabIndex = 10;
            this.lblFooterHint.Text = "Approving gives the student a claim ticket. Other claims on this item go on hold.";
            this.lblFooterHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnDecline
            //
            this.btnDecline.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDecline.Icon =iFOUND.UI.FaIcon.Xmark;
            this.btnDecline.Kind = iFOUND.Controls.ButtonKind.Decline;
            this.btnDecline.Location = new System.Drawing.Point(595, 710);
            this.btnDecline.Name = "btnDecline";
            this.btnDecline.Size = new System.Drawing.Size(143, 42);
            this.btnDecline.TabIndex = 12;
            this.btnDecline.Text = "Decline claim";
            this.btnDecline.Click += new System.EventHandler(this.btnDecline_Click);
            //
            // btnAskProof
            //
            this.btnAskProof.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAskProof.Font =new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnAskProof.Icon = iFOUND.UI.FaIcon.CircleQuestion;
            this.btnAskProof.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnAskProof.Location = new System.Drawing.Point(404, 710);
            this.btnAskProof.Name = "btnAskProof";
            this.btnAskProof.Size = new System.Drawing.Size(181, 42);
            this.btnAskProof.TabIndex = 11;
            this.btnAskProof.Text = "Ask for more proof";
            this.btnAskProof.Click += new System.EventHandler(this.btnAskProof_Click);
            //
            // btnApprove
            //
            this.btnApprove.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApprove.Icon =iFOUND.UI.FaIcon.Check;
            this.btnApprove.Kind = iFOUND.Controls.ButtonKind.Approve;
            this.btnApprove.Location = new System.Drawing.Point(748, 710);
            this.btnApprove.Name = "btnApprove";
            this.btnApprove.Size = new System.Drawing.Size(158, 42);
            this.btnApprove.TabIndex = 13;
            this.btnApprove.Text = "Approve claim";
            this.btnApprove.Click += new System.EventHandler(this.btnApprove_Click);
            //
            // emptyClaims
            //
            this.emptyClaims.Location = new System.Drawing.Point(340, 0);
            this.emptyClaims.Name = "emptyClaims";
            this.emptyClaims.Size = new System.Drawing.Size(930, 768);
            this.emptyClaims.TabIndex = 2;
            this.emptyClaims.Visible = false;
            //
            // ReviewClaimsForm
            //
            this.ClientSize = new System.Drawing.Size(1270, 768);
            this.Controls.Add(this.emptyClaims);
            this.Controls.Add(this.pnlDetail);
            this.Controls.Add(this.pnlQueue);
            this.Name = "ReviewClaimsForm";
            this.Text = "Claims to review";
            this.Resize += new System.EventHandler(this.ReviewClaimsForm_Resize);
            this.pnlQueue.ResumeLayout(false);
            this.pnlQueue.PerformLayout();
            this.pnlQueueClip.ResumeLayout(false);
            this.pnlDetail.ResumeLayout(false);
            this.pnlDetail.PerformLayout();
            this.pnlBanner.ResumeLayout(false);
            this.pnlStudent.ResumeLayout(false);
            this.pnlStudent.PerformLayout();
            this.pnlOnFile.ResumeLayout(false);
            this.pnlOnFile.PerformLayout();
            this.grpChecks.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private iFOUND.Controls.ThemedPanel pnlQueue;
        private iFOUND.Controls.ThemedLabel lblContext;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.InputBox txtBoxSearch;
        private iFOUND.Controls.Chip chipWaiting;
        private iFOUND.Controls.Chip chipApproved;
        private iFOUND.Controls.Chip chipDeclined;
        private iFOUND.Controls.ThemedLabel lblHint;
        private iFOUND.Controls.ThemedPanel pnlQueueTopLine;
        private iFOUND.Controls.ThemedPanel pnlQueueClip;
        private iFOUND.Controls.ThemedPanel pnlQueueList;
        private iFOUND.Controls.ThemedPanel pnlQueueBottomLine;
        private iFOUND.Controls.ThemedLabel lblQueueFooter;
        private iFOUND.Controls.ThemedPanel pnlDetail;
        private iFOUND.Controls.ThemedLabel lblClaimContext;
        private iFOUND.Controls.ThemedLabel lblClaimTitle;
        private iFOUND.Controls.StatusTag tagClaimStatus;
        private iFOUND.Controls.ThemedPanel pnlBanner;
        private iFOUND.Controls.IconBox icoBanner;
        private iFOUND.Controls.ThemedLabel lblBanner;
        private iFOUND.Controls.ActionButton btnCompare;
        private iFOUND.Controls.ThemedPanel pnlStudent;
        private iFOUND.Controls.IconBox icoStudent;
        private iFOUND.Controls.ThemedLabel lblStudentHead;
        private iFOUND.Controls.ThemedLabel lblStudentKey;
        private iFOUND.Controls.ThemedLabel lblStudent;
        private iFOUND.Controls.ThemedLabel lblStudentNoKey;
        private iFOUND.Controls.ThemedLabel lblStudentNo;
        private iFOUND.Controls.ThemedLabel lblPhoneKey;
        private iFOUND.Controls.ThemedLabel lblPhone;
        private iFOUND.Controls.ThemedLabel lblHowKey;
        private iFOUND.Controls.ThemedLabel lblHow;
        private iFOUND.Controls.ThemedPanel pnlOnFile;
        private iFOUND.Controls.IconBox icoOnFile;
        private iFOUND.Controls.ThemedLabel lblOnFileHead;
        private iFOUND.Controls.ThemedLabel lblStaffOnly;
        private iFOUND.Controls.ThemedLabel lblItemKey;
        private iFOUND.Controls.ThemedLabel lblItemValue;
        private iFOUND.Controls.ThemedLabel lblKeptInKey;
        private iFOUND.Controls.ThemedLabel lblKeptIn;
        private iFOUND.Controls.ThemedLabel lblFoundAtKey;
        private iFOUND.Controls.ThemedLabel lblFoundAt;
        private iFOUND.Controls.ThemedLabel lblHiddenKey;
        private iFOUND.Controls.ThemedLabel lblHidden;
        private iFOUND.Controls.ThemedGroupBox grpChecks;
        private iFOUND.Controls.ThemedCheckBox chkMarks;
        private iFOUND.Controls.IconBox icoMarksNote;
        private iFOUND.Controls.ThemedLabel lblMarksNote;
        private iFOUND.Controls.ThemedCheckBox chkPlace;
        private iFOUND.Controls.ThemedCheckBox chkDescription;
        private iFOUND.Controls.ThemedCheckBox chkSchoolID;
        private iFOUND.Controls.ThemedLabel lblMessage;
        private iFOUND.Controls.InputBox txtBoxMessage;
        private iFOUND.Controls.ThemedPanel pnlFooterLine;
        private iFOUND.Controls.ThemedLabel lblFooterHint;
        private iFOUND.Controls.ActionButton btnDecline;
        private iFOUND.Controls.ActionButton btnAskProof;
        private iFOUND.Controls.ActionButton btnApprove;
        private iFOUND.Controls.EmptyState emptyClaims;
    }
}
