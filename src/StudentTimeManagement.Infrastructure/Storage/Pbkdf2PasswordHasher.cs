using System;
using System.Security.Cryptography;
using StudentTimeManagement.Application.Services;

namespace StudentTimeManagement.Infrastructure.Storage
{
    public sealed class Pbkdf2PasswordHasher : IPasswordHasher, IPasswordVerifier
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 600000;

        public PasswordHashResult Hash(string password)
        {
            if (password == null) throw new ArgumentNullException("password");
            byte[] salt = new byte[SaltSize];
            using (RandomNumberGenerator random = RandomNumberGenerator.Create())
                random.GetBytes(salt);

            byte[] hash;
            using (Rfc2898DeriveBytes derive = new Rfc2898DeriveBytes(
                password, salt, Iterations, HashAlgorithmName.SHA256))
                hash = derive.GetBytes(HashSize);

            return new PasswordHashResult(Convert.ToBase64String(hash),
                Convert.ToBase64String(salt), Iterations);
        }

        public bool Verify(string password, string passwordHash, string passwordSalt, int iterations)
        {
            if (password == null || string.IsNullOrWhiteSpace(passwordHash) ||
                string.IsNullOrWhiteSpace(passwordSalt) || iterations <= 0)
                return false;

            try
            {
                byte[] expected = Convert.FromBase64String(passwordHash);
                byte[] salt = Convert.FromBase64String(passwordSalt);
                byte[] actual;
                using (Rfc2898DeriveBytes derive = new Rfc2898DeriveBytes(
                    password, salt, iterations, HashAlgorithmName.SHA256))
                    actual = derive.GetBytes(expected.Length);

                if (actual.Length != expected.Length) return false;
                int difference = 0;
                for (int i = 0; i < actual.Length; i++)
                    difference |= actual[i] ^ expected[i];
                return difference == 0;
            }
            catch (FormatException) { return false; }
            catch (ArgumentException) { return false; }
        }
    }
}