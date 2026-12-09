using System;

namespace iFOUND.Data
{
    // School rules for contact numbers and emails, used everywhere they are saved
    public static class ContactRules
    {
        public const string EmailDomain = "@tarlac.sti.edu.ph";

        // Philippine mobile prefixes (Globe/TM, Smart/TNT/Sun, DITO). Add a new one here when a network opens it.
        private static readonly string[] mobilePrefixes =
        {
            "0904", "0905", "0906", "0907", "0908", "0909", "0910", "0911", "0912", "0913", "0914", "0915",
            "0916", "0917", "0918", "0919", "0920", "0921", "0922", "0923", "0924", "0925", "0926", "0927",
            "0928", "0929", "0930", "0931", "0932", "0933", "0934", "0935", "0936", "0937", "0938", "0939",
            "0940", "0941", "0942", "0943", "0944", "0945", "0946", "0947", "0948", "0949", "0950", "0951",
            "0953", "0954", "0955", "0956", "0957", "0958", "0959", "0960", "0961", "0962", "0963", "0964",
            "0965", "0966", "0967", "0968", "0969", "0970", "0971", "0972", "0973", "0974", "0975", "0976",
            "0977", "0978", "0979", "0980", "0981", "0982", "0985", "0989", "0991", "0992", "0993", "0994",
            "0995", "0996", "0997", "0998", "0999"
        };

        // Optional number: blank stays blank
        public static string CleanContactNumber(string contactNumber)
        {
            return CleanContactNumber(contactNumber, false);
        }

        // Spaces and dashes are allowed while typing; the saved number is 11 digits with a real mobile prefix.
        public static string CleanContactNumber(string contactNumber, bool required)
        {
            string digits = contactNumber == null ? "" : contactNumber.Replace(" ", "").Replace("-", "").Trim();
            if (digits.Length == 0)
            {
                if (required)
                    throw new InvalidInputException("Enter the contact number: 11 digits that start with 09, like 09171234567.");
                return "";
            }

            bool valid = digits.Length == 11;
            foreach (char c in digits)
            {
                if (c < '0' || c > '9')
                    valid = false;
            }
            if (!valid)
                throw new InvalidInputException("Enter an 11-digit contact number that starts with 09, like 09171234567" +
                    (required ? "." : ", or leave it blank."));
            if (Array.IndexOf(mobilePrefixes, digits.Substring(0, 4)) < 0)
                throw new InvalidInputException(digits.Substring(0, 4) + " is not a Philippine mobile prefix. " +
                    "Use a number that starts with one, like 0917, 0908, 0922 or 0969.");
            return digits;
        }

        // Optional email: blank stays blank
        public static string CleanEmail(string email)
        {
            return CleanEmail(email, false);
        }

        // Saved in lower case
        public static string CleanEmail(string email, bool required)
        {
            string clean = email == null ? "" : email.Trim().ToLower();
            if (clean.Length == 0)
            {
                if (required)
                    throw new InvalidInputException("Enter the school email, ending in " + EmailDomain + ".");
                return "";
            }

            int at = clean.IndexOf('@');
            bool valid = clean.EndsWith(EmailDomain) && at > 0 && at == clean.LastIndexOf('@')
                && !clean.Contains(" ") && clean.Length <= 100;
            if (!valid)
                throw new InvalidInputException("Enter the school email, ending in " + EmailDomain +
                    (required ? "." : ", or leave it blank."));
            return clean;
        }
    }
}
