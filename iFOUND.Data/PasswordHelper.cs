using System;
using System.Security.Cryptography;

namespace iFOUND.Data
{
    // PBKDF2 (Rfc2898DeriveBytes, SHA-1, 10,000 rounds) with a random 16-byte salt per user.
    // A slow hash with a salt means a leaked database doesn't give away the passwords.
    public static class PasswordHelper
    {
        private const int Iterations = 10000;
        private const int HashSize = 32;
        private const int SaltSize = 16;

        public static byte[] NewSalt()
        {
            byte[] salt = new byte[SaltSize];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }
            return salt;
        }

        public static byte[] Hash(string password, byte[] salt)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations))
            {
                return pbkdf2.GetBytes(HashSize);
            }
        }

        public static bool Verify(string password, byte[] hash, byte[] salt)
        {
            byte[] test = Hash(password, salt);
            if (test.Length != hash.Length)
                return false;

            // Compare every byte so the time taken doesn't hint how much matched
            int diff = 0;
            for (int i = 0; i < hash.Length; i++)
                diff |= test[i] ^ hash[i];
            return diff == 0;
        }

        // Rules shown on the first sign-in and account screens
        public static string CheckStrength(string password)
        {
            if (password.Length < 8)
                return "Use at least 8 characters.";

            bool hasLetter = false;
            bool hasDigit = false;
            foreach (char c in password)
            {
                if (char.IsLetter(c)) hasLetter = true;
                if (char.IsDigit(c)) hasDigit = true;
            }
            if (!hasLetter || !hasDigit)
                return "Use at least one letter and one number.";
            return null;
        }
    }
}
