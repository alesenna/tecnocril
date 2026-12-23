using System;
using System.Security.Cryptography;

namespace Tecnocril.Services.Security
{
    public static class PasswordHasher
    {
        private const string Prefix = "PBKDF2$";
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100000;

        public static string Hash(string plainPassword)
        {
            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(salt);

            byte[] hash;
            using (var pbkdf2 = new Rfc2898DeriveBytes(plainPassword ?? string.Empty, salt, Iterations, HashAlgorithmName.SHA256))
                hash = pbkdf2.GetBytes(HashSize);

            return $"{Prefix}{Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        public static bool Verify(string plainPassword, string storedPassword, out bool needsRehash)
        {
            needsRehash = false;
            if (storedPassword == null) return false;

            if (!storedPassword.StartsWith(Prefix, StringComparison.Ordinal))
            {
                bool match = string.Equals(plainPassword ?? string.Empty, storedPassword, StringComparison.Ordinal);
                needsRehash = match;
                return match;
            }

            try
            {
                string[] parts = storedPassword.Split('$');
                if (parts.Length != 4) return false;
                int iter = int.Parse(parts[1]);
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expected = Convert.FromBase64String(parts[3]);

                byte[] actual;
                using (var pbkdf2 = new Rfc2898DeriveBytes(plainPassword ?? string.Empty, salt, iter, HashAlgorithmName.SHA256))
                    actual = pbkdf2.GetBytes(expected.Length);

                if (actual.Length != expected.Length) return false;
                int diff = 0;
                for (int i = 0; i < actual.Length; i++) diff |= actual[i] ^ expected[i];
                return diff == 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
