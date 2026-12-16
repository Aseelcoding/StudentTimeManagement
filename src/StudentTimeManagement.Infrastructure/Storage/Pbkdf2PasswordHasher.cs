using System;
using System.Security.Cryptography;
using StudentTimeManagement.Application.Services;

namespace StudentTimeManagement.Infrastructure.Storage
{
    public sealed class Pbkdf2PasswordHasher : IPasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 600000;

        public PasswordHashResult Hash(string password)
        {
            if (password == null) throw new ArgumentNullException("password");

            byte[] salt = new byte[SaltSize];
            using (RandomNumberGenerator random = RandomNumberGenerator.Create())
            {
                random.GetBytes(salt);
            }

            byte[] hash;
            using (Rfc2898DeriveBytes deriveBytes =
                new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                hash = deriveBytes.GetBytes(HashSize);
            }

            return new PasswordHashResult(
                Convert.ToBase64String(hash),
                Convert.ToBase64String(salt),
                Iterations);
        }
    }
}