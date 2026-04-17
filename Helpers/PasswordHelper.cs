using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Logistic.Helpers
{
    public static class PasswordHelper
    {
        public static bool Verify(string password, string storedHash, string salt)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(storedHash))
            {
                return false;
            }

            var candidates = new[]
            {
                password,
                ComputeSha256Hex(password),
                ComputeSha256Base64(password),
                string.IsNullOrWhiteSpace(salt) ? null : ComputeSha256Hex(salt + password),
                string.IsNullOrWhiteSpace(salt) ? null : ComputeSha256Hex(password + salt),
                string.IsNullOrWhiteSpace(salt) ? null : ComputeSha256Base64(salt + password),
                string.IsNullOrWhiteSpace(salt) ? null : ComputeSha256Base64(password + salt)
            }.Where(x => !string.IsNullOrWhiteSpace(x));

            return candidates.Any(candidate =>
                string.Equals(candidate, storedHash, StringComparison.OrdinalIgnoreCase));
        }

        private static string ComputeSha256Hex(string value)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(value));
                return BitConverter.ToString(bytes).Replace("-", string.Empty).ToLowerInvariant();
            }
        }

        private static string ComputeSha256Base64(string value)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(value));
                return Convert.ToBase64String(bytes);
            }
        }
    }
}
