using System;
using System.ComponentModel;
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
    public partial class ReportsForm : PageForm
    {
        private static readonly CultureInfo english = CultureInfo.InvariantCulture;
        private bool loading = true;
        // -1 until the report has loaded
        private int nearArchiveCount = -1;

        public ReportsForm()
        {
            InitializeComponent();
            cboPeriod.SelectedIndex = 1;
        }

        public override void OnPageShown(object data)
        {
            if (IsDesignMode)
                return;
            loading = false;
            LoadReport();
        }

        public override bool ReloadsByItself
        {
            get { return true; }
        }

        public override void RefreshPage()
        {
            LoadReport();
        }

        // Start of the chosen period: the last 7 days are today and the 6 days before it.
        // The school year starts in August.
        private DateTime GetPeriodStart()
        {
            DateTime today = AppClock.Today;
            if (cboPeriod.SelectedIndex == 0)
                return today.AddDays(-6);
            if (cboPeriod.SelectedIndex == 1)
                return today.AddDays(-29);
            int year = today.Month >= 8 ? today.Year : today.Year - 1;
            return new DateTime(year, 8, 1);
        }

        private string GetPeriodText()
        {
            if (cboPeriod.SelectedIndex == 0)
                return "in the last 7 days";
            if (cboPeriod.SelectedIndex == 1)
                return "in the last 30 days";
            return "this school year";
        }

        private void LoadReport()
        {
            if (loading)
                return;

            DateTime fromDate = GetPeriodStart();
            DataRow summary;
            DataTable categories, places, nearArchive;
            int archiveDays;
            try
            {
                summary = ItemRepository.GetReportSummary(fromDate);
                categories = ItemRepository.GetItemsByCategory(fromDate);
                places = ItemRepository.GetItemsByPlace(fromDate);
                nearArchive = ItemRepository.GetItemsNearArchive();
                archiveDays = LookupRepository.GetSettingInt("ArchiveAfterDays", 60);
            }
            catch (SqlException ex)
            {
                ShowError("The report could not be loaded.\n\n" + ex.Message);
                return;
            }

            DisplaySummary(summary);
            DisplayCharts(categories, places, Convert.ToInt32(summary["Logged"]));
            DisplayNearArchive(nearArchive, archiveDays);
        }

        private void DisplaySummary(DataRow summary)
        {
            int logged = Convert.ToInt32(summary["Logged"]);
            int returned = Convert.ToInt32(summary["Returned"]);
            int loggedAndReturned = Convert.ToInt32(summary["LoggedAndReturned"]);

            lblContext.Text = "For " + GetPeriodText().Replace("in the ", "the ");
            lblLoggedValue.Text = logged.ToString();
            lblReturnedValue.Text = returned.ToString();

            if (logged > 0)
                lblRateValue.Text = Math.Round(loggedAndReturned * 100.0 / logged).ToString() + "%";
            else
                lblRateValue.Text = "–";
            lblRateHelper.Text = loggedAndReturned.ToString() + " of " + logged.ToString() + " logged this period";

            if (summary["AverageDays"] == DBNull.Value)
                lblAverageValue.Text = "–";
            else
                lblAverageValue.Text = Convert.ToDouble(summary["AverageDays"]).ToString("0.0", english);

            // The small gray words sit right after the big number
            lblRateValue.Width = TextWidth(lblRateValue) + 4;
            lblAverageValue.Width = TextWidth(lblAverageValue) + 4;
            lblRateHelper.Left = lblRateValue.Right + 5;
            lblAverageHelper.Left = lblAverageValue.Right + 5;
        }

        // Width of the letters only; a label's own Width has some empty space after the text
        private static int TextWidth(Label label)
        {
            using (Graphics g = label.CreateGraphics())
            {
                SizeF size = g.MeasureString(label.Text, label.Font, PointF.Empty, StringFormat.GenericTypographic);
                return (int)size.Width;
            }
        }

        private void DisplayCharts(DataTable categories, DataTable places, int logged)
        {
            lblCategoriesNote.Text = "Items logged " + GetPeriodText() + " (" + logged.ToString() + " in all)";
            lblPlacesNote.Text = "Places, most items first (" + logged.ToString() + " in all)";

            chartCategories.DataSource = categories;
            chartPlaces.DataSource = places;
            lblNoCategories.Visible = categories.Rows.Count == 0;
            lblNoPlaces.Visible = places.Rows.Count == 0;

            pnlCategories.Height = Math.Max(chartCategories.Bottom, lblNoCategories.Bottom) + 16;
            pnlPlaces.Height = Math.Max(chartPlaces.Bottom, lblNoPlaces.Bottom) + 16;
        }

        private void DisplayNearArchive(DataTable items, int archiveDays)
        {
            int count = items.Rows.Count;
            nearArchiveCount = count;
            pnlArchiveChip.Visible = count > 0;

            if (count == 0)
            {
                lblAttentionText.Text = "No item reaches " + archiveDays.ToString() + " days in the next 7 days.";
            }
            else
            {
                if (count == 1)
                    lblArchiveChip.Text = "1 item reaches " + archiveDays.ToString() + " days in the next 7 days";
                else
                    lblArchiveChip.Text = count.ToString() + " items reach " + archiveDays.ToString() + " days in the next 7 days";

                // "A on Dec 5, B on Dec 6 and C on Dec 8."
                string names = "";
                for (int i = 0; i < count; i++)
                {
                    DataRow row = items.Rows[i];
                    string item = row["ItemName"].ToString() + " on " + Convert.ToDateTime(row["ArchiveDate"]).ToString("MMM d", english);
                    if (i == 0)
                        names = item;
                    else if (i == count - 1)
                        names += " and " + item;
                    else
                        names += ", " + item;
                }
                if (count == 1)
                    lblAttentionText.Text = names + ". Check it before it moves to the archive.";
                else
                    lblAttentionText.Text = names + ". Check them before they move to the archive.";
            }
            LayoutSideCards();
        }

        // The text in the two cards on the right wraps at the card's width, and the cards stack
        private void LayoutSideCards()
        {
            int howPadding = pnlHowWeCount.Height - lblHowText.Bottom;
            lblArchiveChip.MaximumSize = new Size(pnlArchiveChip.Width - lblArchiveChip.Left, 0);
            lblAttentionText.MaximumSize = new Size(pnlAttention.Width - lblAttentionText.Left - 20, 0);
            lblHowText.MaximumSize = new Size(pnlHowWeCount.Width - lblHowText.Left - 16, 0);

            if (nearArchiveCount == 0)
            {
                lblAttentionText.Top = pnlArchiveChip.Top;
            }
            else
            {
                pnlArchiveChip.Height = lblArchiveChip.Height + 10;
                iconArchive.Top = (pnlArchiveChip.Height - iconArchive.Height) / 2 + 1;
                lblAttentionText.Top = pnlArchiveChip.Bottom + 10;
            }
            btnSeeItems.Top = lblAttentionText.Bottom + 10;
            pnlAttention.Height = btnSeeItems.Bottom + 16;
            pnlHowWeCount.Top = pnlAttention.Bottom + 16;
            pnlHowWeCount.Height = lblHowText.Bottom + howPadding;
        }

        private void ReportsForm_Resize(object sender, EventArgs e)
        {
            btnPrint.Left = btnSavePdf.Left - 10 - btnPrint.Width;
            if (nearArchiveCount >= 0)
                LayoutSideCards();
        }

        private void cboPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void btnSeeItems_Click(object sender, EventArgs e)
        {
            GoTo("AllItems", AllItemsForm.StatusFilter("InOffice"));
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (printDialog.ShowDialog(this) != DialogResult.OK)
                return;
            try
            {
                printDocument.Print();
            }
            catch (InvalidPrinterException ex)
            {
                ShowError("The printer could not be used.\n\n" + ex.Message);
            }
            catch (Win32Exception ex)
            {
                ShowError("Printing stopped.\n\n" + ex.Message);
            }
        }

        // Prints the same pages to Windows' built-in PDF printer, straight into the chosen file
        private void btnSavePdf_Click(object sender, EventArgs e)
        {
            savePdfDialog.FileName = "iFOUND report " + AppClock.Today.ToString("yyyy-MM-dd") + ".pdf";
            if (savePdfDialog.ShowDialog(this) != DialogResult.OK)
                return;

            PrinterSettings oldSettings = printDocument.PrinterSettings;
            try
            {
                PrinterSettings pdf = new PrinterSettings();
                pdf.PrinterName = "Microsoft Print to PDF";
                if (!pdf.IsValid)
                    throw new InvalidPrinterException(pdf);
                pdf.PrintToFile = true;
                pdf.PrintFileName = savePdfDialog.FileName;
                printDocument.PrinterSettings = pdf;
                printDocument.Print();
                MessageBox.Show(this, "The report was saved to\n" + savePdfDialog.FileName, "iFOUND", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidPrinterException)
            {
                ShowError("Saving as PDF needs the \"Microsoft Print to PDF\" printer, which is not installed on this computer. Use Print instead.");
            }
            catch (Win32Exception ex)
            {
                ShowError("The PDF could not be saved.\n\n" + ex.Message);
            }
            finally
            {
                printDocument.PrinterSettings = oldSettings;
            }
        }

        // One page: the numbers, then both charts side by side. Paper is white, so the light colors are used.
        private void printDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Palette light = Palette.CreateLight();
            float x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;
            float half = e.MarginBounds.Width / 2f;

            using (Font titleFont = new Font(AppFonts.RubikSemiBold, 20F, FontStyle.Regular, GraphicsUnit.Point))
            using (Font headFont = new Font(AppFonts.RubikSemiBold, 12F, FontStyle.Regular, GraphicsUnit.Point))
            using (Font textFont = new Font(AppFonts.Nunito, 10F, FontStyle.Regular, GraphicsUnit.Point))
            using (SolidBrush ink = new SolidBrush(light.Ink))
            using (SolidBrush ink2 = new SolidBrush(light.Ink2))
            {
                g.DrawString("iFOUND report", titleFont, ink, x, y);
                y += 40;
                g.DrawString(lblContext.Text + ", printed " + AppClock.Now.ToString("MMM d, yyyy h:mm tt", english), textFont, ink2, x, y);
                y += 34;

                g.DrawString(lblLogged.Text + ": " + lblLoggedValue.Text, textFont, ink, x, y);
                g.DrawString(lblRate.Text + ": " + lblRateValue.Text + " (" + lblRateHelper.Text + ")", textFont, ink, x + half, y);
                y += 22;
                g.DrawString(lblReturned.Text + ": " + lblReturnedValue.Text, textFont, ink, x, y);
                g.DrawString(lblAverage.Text + ": " + lblAverageValue.Text + " " + lblAverageHelper.Text, textFont, ink, x + half, y);
                y += 40;

                g.DrawString(lblCategoriesTitle.Text, headFont, ink, x, y);
                g.DrawString(lblPlacesTitle.Text, headFont, ink, x + half, y);
                y += 24;
                g.DrawString(lblCategoriesNote.Text, textFont, ink2, x, y);
                g.DrawString(lblPlacesNote.Text, textFont, ink2, x + half, y);
                y += 30;

                DrawChartImage(g, chartCategories, light, x, y, (int)half - 16);
                DrawChartImage(g, chartPlaces, light, x + half, y, (int)half - 16);
                y += Math.Max(chartCategories.Height, chartPlaces.Height) + 30;

                g.DrawString(lblHowText.Text, textFont, ink2, new RectangleF(x, y, e.MarginBounds.Width, 60));
            }
            e.HasMorePages = false;
        }

        // The chart is drawn on a picture first, because text drawn straight to a printer comes out tiny
        private void DrawChartImage(Graphics g, BarChart chart, Palette palette, float x, float y, int width)
        {
            if (chart.DataSource == null || chart.DataSource.Rows.Count == 0)
                return;
            using (Bitmap picture = new Bitmap(width, chart.Height))
            using (Graphics pictureGraphics = Graphics.FromImage(picture))
            {
                pictureGraphics.Clear(palette.Surface);
                chart.DrawChart(pictureGraphics, new Rectangle(0, 0, width, chart.Height), palette);
                g.DrawImage(picture, x, y, width, chart.Height);
            }
        }
    }
}
