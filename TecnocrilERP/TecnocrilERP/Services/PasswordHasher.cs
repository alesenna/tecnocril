using System;
using System.Security.Cryptography;

namespace TecnocrilERP.Services
{
    /// <summary>
    /// Hash seguro PBKDF2-SHA256 com suporte transparente a verificacao de senhas legadas
    /// migradas em texto puro do Paradox (acesso.DB), permitindo upgrade automatico no login.
    /// </summary>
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
            using (var pbkdf2 = new Rfc2898DeriveBytes(plainPassword ?? "", salt, Iterations, HashAlgorithmName.SHA256))
                hash = pbkdf2.GetBytes(HashSize);

            return $"{Prefix}{Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        public static bool IsHashed(string stored)
        {
            return !string.IsNullOrEmpty(stored) && stored.StartsWith(Prefix, StringComparison.Ordinal);
        }

        public static bool Verify(string plainPassword, string storedPassword, out bool needsRehash)
        {
            needsRehash = false;
            if (storedPassword == null) return false;

            if (!IsHashed(storedPassword))
            {
                // Compatibilidade com senhas migradas diretamente do Paradox (texto puro)
                bool match = string.Equals(plainPassword ?? "", storedPassword, StringComparison.Ordinal);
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
                using (var pbkdf2 = new Rfc2898DeriveBytes(plainPassword ?? "", salt, iter, HashAlgorithmName.SHA256))
                    actual = pbkdf2.GetBytes(expected.Length);

                return FixedTimeEquals(actual, expected);
            }
            catch
            {
                return false;
            }
        }

        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++)
                diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}
