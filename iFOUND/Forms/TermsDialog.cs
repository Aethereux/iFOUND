using System;
using System.Windows.Forms;

namespace iFOUND
{
    // Terms of Service, opened from the sign-in screen
    public partial class TermsDialog : DialogForm
    {
        private const string Terms =
            "1. Who can use iFOUND\r\n" +
            "iFOUND is for the students, faculty and staff of STI College Tarlac. Accounts are made by the Lost & Found Office. " +
            "Keep your password private. You are responsible for everything done with your account.\r\n\r\n" +
            "2. Reporting and turning in items\r\n" +
            "Report lost and found items truthfully. A found item belongs to its owner: bring it to the Lost & Found Office " +
            "during office hours, and do not keep it or give it to someone else.\r\n\r\n" +
            "3. Claiming items\r\n" +
            "Claim only items that are yours. The office checks your proof, your answers and your school ID before giving an item back. " +
            "A false claim, or a claim made for someone else without their consent, may be reported to the school for disciplinary action " +
            "under the student handbook.\r\n\r\n" +
            "4. Picking up an item\r\n" +
            "An approved claim comes with a claim ticket. Bring the ticket and your school ID to the office before the ticket expires. " +
            "After that, the item goes back to the office and others may claim it.\r\n\r\n" +
            "5. Unclaimed items\r\n" +
            "Items that are not claimed within the period set by the office are moved to the archive and handled according to school policy.\r\n\r\n" +
            "6. Your information\r\n" +
            "iFOUND stores your name, student or employee number, course, contact number and school email, and the reports, claims " +
            "and photos you send. The office uses them only to return lost items and to contact you about them, following the " +
            "Data Privacy Act of 2012 (Republic Act No. 10173). Every action in iFOUND is recorded in an activity log.\r\n\r\n" +
            "7. Care of items\r\n" +
            "The office keeps found items with reasonable care, but it is not responsible for loss or damage that happened before " +
            "an item was turned in.\r\n\r\n" +
            "8. Changes to these terms\r\n" +
            "The office may update these terms. Using iFOUND after a change means you accept the updated terms.\r\n\r\n" +
            "Questions? Visit the Lost & Found Office.";

        public TermsDialog()
        {
            InitializeComponent();
            lblTerms.Text = Terms;
        }
    }
}
