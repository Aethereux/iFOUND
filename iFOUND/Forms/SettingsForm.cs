using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.Controls;
using iFOUND.Data;

namespace iFOUND
{
    public partial class SettingsForm : PageForm
    {
        private List<string> categories = new List<string>();
        private List<string> places = new List<string>();

        private int designHeight;
        private int numberBoxWidth;
        private int unitGap;
        private int lockersGap;
        private int chipsWidth = 0;

        public SettingsForm()
        {
            InitializeComponent();
            designHeight = ClientSize.Height;
            numberBoxWidth = txtBoxArchiveDays.Width;
            unitGap = lblArchiveDaysUnit.Left - txtBoxArchiveDays.Right;
            lockersGap = pnlLockers.Width - txtBoxLockers.Right;
            txtBoxNewCategory.TextBox.KeyDown += new KeyEventHandler(txtBoxNewCategory_KeyDown);
            txtBoxNewPlace.TextBox.KeyDown += new KeyEventHandler(txtBoxNewPlace_KeyDown);
        }

        public override void OnPageShown(object data)
        {
            if (IsDesignMode)
                return;
            LoadSettings();
        }

        public override void RefreshPage()
        {
            if (IsDesignMode)
                return;
            LoadSettings();
        }

        private void LoadSettings()
        {
            try
            {
                Dictionary<string, string> settings = LookupRepository.GetSettings();
                txtBoxArchiveDays.Text = ValueOf(settings, "ArchiveAfterDays");
                txtBoxTicketDays.Text = ValueOf(settings, "TicketExpiryDays");
                txtBoxMaxClaims.Text = ValueOf(settings, "MaxOpenClaims");
                txtBoxOfficeHours.Text = ValueOf(settings, "OfficeHours");
                txtBoxLockers.Text = LookupRepository.GetLockerCount("Locker").ToString();
                txtBoxDrawers.Text = LookupRepository.GetLockerCount("Drawer").ToString();

                categories = LookupRepository.GetCategoryNames();
                places = LookupRepository.GetLocationNames();
                DisplayCategories();
                DisplayPlaces();
                ClearErrors();
            }
            catch (SqlException ex)
            {
                ShowError("The settings could not be loaded.\n\n" + ex.Message);
            }
        }

        private static string ValueOf(Dictionary<string, string> settings, string key)
        {
            string value;
            if (settings.TryGetValue(key, out value))
                return value;
            return "";
        }

        private void DisplayCategories()
        {
            DisplayChips(pnlCategoryChips, categories, new EventHandler(categoryChip_RemoveClicked));
            LayoutListCard(pnlCategories, pnlCategoryChips, txtBoxNewCategory, btnAddCategory);
            pnlPlaces.Top = pnlCategories.Bottom + 14;
        }

        private void DisplayPlaces()
        {
            DisplayChips(pnlPlaceChips, places, new EventHandler(placeChip_RemoveClicked));
            LayoutListCard(pnlPlaces, pnlPlaceChips, txtBoxNewPlace, btnAddPlace);
        }

        // One chip per name, wrapping to a new row like the design (6px apart)
        private void DisplayChips(Panel container, List<string> names, EventHandler removeHandler)
        {
            container.SuspendLayout();
            for (int i = container.Controls.Count - 1; i >= 0; i--)
            {
                Control old = container.Controls[i];
                container.Controls.Remove(old);
                old.Dispose();
            }

            int x = 0;
            int y = 0;
            foreach (string name in names)
            {
                ListChip chip = new ListChip();
                chip.ItemText = name;
                if (x > 0 && x + chip.Width > container.Width)
                {
                    x = 0;
                    y += chip.Height + 6;
                }
                chip.Location = new Point(x, y);
                chip.RemoveClicked += removeHandler;
                container.Controls.Add(chip);
                x += chip.Width + 6;
            }
            container.Height = names.Count == 0 ? 0 : y + 32;
            container.ResumeLayout();
        }

        private void LayoutListCard(Panel card, Panel chips, InputBox input, ActionButton button)
        {
            int top = chips.Height == 0 ? chips.Top : chips.Bottom + 12;
            input.Top = top;
            button.Top = top;
            card.Height = top + input.Height + 15;
        }

        private void SettingsForm_Resize(object sender, EventArgs e)
        {
            // The footer stays at the bottom of the window with its two buttons side by side
            pnlFooter.Top = Math.Max(ClientSize.Height, designHeight) - pnlFooter.Height;
            btnCancel.Left = btnSave.Left - 10 - btnCancel.Width;

            // Number boxes keep their size: in Rules each box sits just before its unit, in Lockers they stay on the right
            txtBoxArchiveDays.SetBounds(lblArchiveDaysUnit.Left - unitGap - numberBoxWidth, txtBoxArchiveDays.Top, numberBoxWidth, txtBoxArchiveDays.Height);
            txtBoxTicketDays.SetBounds(lblTicketDaysUnit.Left - unitGap - numberBoxWidth, txtBoxTicketDays.Top, numberBoxWidth, txtBoxTicketDays.Height);
            txtBoxMaxClaims.SetBounds(lblMaxClaimsUnit.Left - unitGap - numberBoxWidth, txtBoxMaxClaims.Top, numberBoxWidth, txtBoxMaxClaims.Height);
            txtBoxLockers.SetBounds(pnlLockers.Width - lockersGap - numberBoxWidth, txtBoxLockers.Top, numberBoxWidth, txtBoxLockers.Height);
            txtBoxDrawers.SetBounds(pnlLockers.Width - lockersGap - numberBoxWidth, txtBoxDrawers.Top, numberBoxWidth, txtBoxDrawers.Height);

            txtBoxNewCategory.Width = btnAddCategory.Left - 8 - txtBoxNewCategory.Left;
            txtBoxNewPlace.Width = btnAddPlace.Left - 8 - txtBoxNewPlace.Left;

            // The chips wrap again when their card changes width
            if (categories.Count + places.Count > 0 && pnlCategoryChips.Width != chipsWidth)
            {
                chipsWidth = pnlCategoryChips.Width;
                DisplayCategories();
                DisplayPlaces();
            }
        }

        private void categoryChip_RemoveClicked(object sender, EventArgs e)
        {
            categories.Remove(((ListChip)sender).ItemText);
            DisplayCategories();
        }

        private void placeChip_RemoveClicked(object sender, EventArgs e)
        {
            places.Remove(((ListChip)sender).ItemText);
            DisplayPlaces();
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            try
            {
                AddName(categories, txtBoxNewCategory, "category", 50);
                DisplayCategories();
            }
            catch (InvalidInputException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnAddPlace_Click(object sender, EventArgs e)
        {
            try
            {
                AddName(places, txtBoxNewPlace, "place", 100);
                DisplayPlaces();
            }
            catch (InvalidInputException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void AddName(List<string> names, InputBox input, string word, int maxLength)
        {
            string name = input.Text.Trim();
            if (name.Length == 0)
                throw new InvalidInputException("Type the name of the " + word + " first.");
            if (name.Length > maxLength)
                throw new InvalidInputException("A " + word + " name can have up to " + maxLength.ToString() + " characters.");
            foreach (string n in names)
            {
                if (string.Equals(n, name, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidInputException("\"" + n + "\" is already on the list.");
            }
            names.Add(name);
            input.Text = "";
            input.Focus();
        }

        private void txtBoxNewCategory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;
            e.SuppressKeyPress = true;
            btnAddCategory.PerformClick();
        }

        private void txtBoxNewPlace_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;
            e.SuppressKeyPress = true;
            btnAddPlace.PerformClick();
        }

        private void txtBoxLockers_TextChanged(object sender, EventArgs e)
        {
            int count;
            if (Int32.TryParse(txtBoxLockers.Text.Trim(), out count) && count >= 1 && count <= 99)
                lblLockers.Text = "Number of lockers (L-01 to L-" + count.ToString("00") + ")";
        }

        private void txtBoxDrawers_TextChanged(object sender, EventArgs e)
        {
            int count;
            if (Int32.TryParse(txtBoxDrawers.Text.Trim(), out count) && count >= 1 && count <= 99)
                lblDrawers.Text = "Number of drawers (D-01 to D-" + count.ToString("00") + ")";
        }

        // Throws InvalidInputException (and marks the box red) when the box isn't a whole number in range
        private int ReadNumber(InputBox box, string what, int min, int max)
        {
            int value;
            if (!Int32.TryParse(box.Text.Trim(), out value) || value < min || value > max)
            {
                box.HasError = true;
                box.Focus();
                throw new InvalidInputException("Enter a whole number from " + min.ToString() + " to " + max.ToString() + " for " + what + ".");
            }
            return value;
        }

        private void ClearErrors()
        {
            txtBoxArchiveDays.HasError = false;
            txtBoxTicketDays.HasError = false;
            txtBoxMaxClaims.HasError = false;
            txtBoxOfficeHours.HasError = false;
            txtBoxLockers.HasError = false;
            txtBoxDrawers.HasError = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ClearErrors();
            try
            {
                int archiveDays = ReadNumber(txtBoxArchiveDays, "the days before the archive", 1, 365);
                int ticketDays = ReadNumber(txtBoxTicketDays, "the days before a claim ticket expires", 1, 30);
                int maxClaims = ReadNumber(txtBoxMaxClaims, "the open claims per student", 1, 10);
                int lockers = ReadNumber(txtBoxLockers, "the number of lockers", 1, 99);
                int drawers = ReadNumber(txtBoxDrawers, "the number of drawers", 1, 99);

                string officeHours = txtBoxOfficeHours.Text.Trim();
                if (officeHours.Length == 0)
                {
                    txtBoxOfficeHours.HasError = true;
                    throw new InvalidInputException("Enter the office days and times, like Mon to Fri, 8:00 AM to 5:00 PM.");
                }
                if (categories.Count == 0 || places.Count == 0)
                    throw new InvalidInputException("Keep at least one category and one place on campus.");

                Dictionary<string, string> settings = new Dictionary<string, string>();
                settings.Add("ArchiveAfterDays", archiveDays.ToString());
                settings.Add("TicketExpiryDays", ticketDays.ToString());
                settings.Add("MaxOpenClaims", maxClaims.ToString());
                settings.Add("OfficeHours", officeHours);

                LookupRepository.SaveOfficeSettings(settings, categories, places, lockers, drawers, Session.CurrentUser.UserID);
                MessageBox.Show(this, "Settings saved.", "iFOUND", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSettings();
            }
            catch (InvalidInputException ex)
            {
                ShowError(ex.Message);
            }
            catch (SqlException ex)
            {
                ShowError("The settings could not be saved. Nothing was changed.\n\n" + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            GoTo("AdminHome");
        }
    }
}
