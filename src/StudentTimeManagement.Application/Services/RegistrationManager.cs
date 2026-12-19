using System;
using System.Linq;
using System.Security.Cryptography;
using StudentTimeManagement.Application.Interfaces;
using StudentTimeManagement.Domain.Entities;

namespace StudentTimeManagement.Application.Services
{
    public sealed class RegistrationManager
    {
        private const int MinimumPasswordLength = 8;
        private readonly IUserRepository _users;
        private readonly IPasswordHasher _passwordHasher;

        public RegistrationManager(IUserRepository users, IPasswordHasher passwordHasher)
        {
            _users = users ?? throw new ArgumentNullException("users");
            _passwordHasher = passwordHasher ?? throw new ArgumentNullException("passwordHasher");
        }

        public string Register(string studentId, string fullName, string username, string password)
        {
            if (string.IsNullOrWhiteSpace(studentId))
                throw new ArgumentException("Student ID is required.", "studentId");
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Full name is required.", "fullName");
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username is required.", "username");
            if (string.IsNullOrEmpty(password) || password.Length < MinimumPasswordLength)
                throw new ArgumentException("Password must contain at least 8 characters.", "password");

            string normalizedUsername = username.Trim();
            if (_users.GetAll().Any(user =>
                string.Equals(user.Username, normalizedUsername, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("This username is already registered.");
            }

            PasswordHashResult hash = _passwordHasher.Hash(password);
            string recoveryCode = RecoveryCodeGenerator.Create();
            PasswordHashResult recoveryHash = _passwordHasher.Hash(
                RecoveryCodeGenerator.Normalize(recoveryCode));

            StudentAccount account = new StudentAccount(
                studentId.Trim(), fullName.Trim(), normalizedUsername,
                hash.Hash, hash.Salt, hash.Iterations,
                recoveryHash.Hash, recoveryHash.Salt, recoveryHash.Iterations);
            _users.Add(account);
            return recoveryCode;
        }
    }

    public interface IPasswordHasher
    {
        PasswordHashResult Hash(string password);
    }

    public sealed class PasswordHashResult
    {
        public PasswordHashResult(string hash, string salt, int iterations)
        {
            Hash = hash;
            Salt = salt;
            Iterations = iterations;
        }

        public string Hash { get; private set; }
        public string Salt { get; private set; }
        public int Iterations { get; private set; }
    }

    public sealed class PasswordRecoveryManager
    {
        private const int MinimumPasswordLength = 8;
        private readonly IUserRepository _users;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IPasswordVerifier _passwordVerifier;

        public PasswordRecoveryManager(IUserRepository users, IPasswordHasher passwordHasher,
            IPasswordVerifier passwordVerifier)
        {
            _users = users ?? throw new ArgumentNullException("users");
            _passwordHasher = passwordHasher ?? throw new ArgumentNullException("passwordHasher");
            _passwordVerifier = passwordVerifier ?? throw new ArgumentNullException("passwordVerifier");
        }

        // Returns null when the account or recovery code cannot be verified.
        public string ResetPassword(string username, string recoveryCode, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(recoveryCode))
                return null;
            if (string.IsNullOrEmpty(newPassword) || newPassword.Length < MinimumPasswordLength)
                throw new ArgumentException("Password must contain at least 8 characters.", "newPassword");

            StudentAccount account = _users.GetAll().FirstOrDefault(user =>
                string.Equals(user.Username, username.Trim(), StringComparison.OrdinalIgnoreCase));

            if (account == null || string.IsNullOrWhiteSpace(account.RecoveryCodeHash) ||
                string.IsNullOrWhiteSpace(account.RecoveryCodeSalt) || account.RecoveryCodeIterations <= 0)
                return null;

            string normalizedCode = RecoveryCodeGenerator.Normalize(recoveryCode);
            if (!_passwordVerifier.Verify(normalizedCode, account.RecoveryCodeHash,
                account.RecoveryCodeSalt, account.RecoveryCodeIterations))
                return null;

            PasswordHashResult passwordHash = _passwordHasher.Hash(newPassword);
            string replacementCode = RecoveryCodeGenerator.Create();
            PasswordHashResult recoveryHash = _passwordHasher.Hash(
                RecoveryCodeGenerator.Normalize(replacementCode));

            account.UpdateCredentials(passwordHash.Hash, passwordHash.Salt, passwordHash.Iterations,
                recoveryHash.Hash, recoveryHash.Salt, recoveryHash.Iterations);
            _users.Update(account);

            // Rotate the code after use to prevent replay.
            return replacementCode;
        }

        // Older accounts receive a recovery code the first time they sign in after this update.
        public string EnsureRecoveryCode(StudentAccount account)
        {
            if (account == null) throw new ArgumentNullException("account");
            if (!string.IsNullOrWhiteSpace(account.RecoveryCodeHash))
                return null;

            string code = RecoveryCodeGenerator.Create();
            PasswordHashResult hash = _passwordHasher.Hash(RecoveryCodeGenerator.Normalize(code));
            account.SetRecoveryCode(hash.Hash, hash.Salt, hash.Iterations);
            _users.Update(account);
            return code;
        }
    }

    internal static class RecoveryCodeGenerator
    {
        private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

        public static string Create()
        {
            byte[] randomBytes = new byte[16];
            char[] code = new char[16];

            using (RandomNumberGenerator random = RandomNumberGenerator.Create())
                random.GetBytes(randomBytes);

            for (int i = 0; i < randomBytes.Length; i++)
                code[i] = Alphabet[randomBytes[i] & 31];

            return string.Join("-", Enumerable.Range(0, 4)
                .Select(index => new string(code, index * 4, 4)));
        }

        public static string Normalize(string code)
        {
            return (code ?? string.Empty).Replace("-", string.Empty)
                .Replace(" ", string.Empty).Trim().ToUpperInvariant();
        }
    }

}