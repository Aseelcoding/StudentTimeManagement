using System;

namespace StudentTimeManagement.Domain.Entities
{
    /// <summary>
    /// A registered student account. Student IDs are descriptive and are not unique keys.
    /// </summary>
    public sealed class StudentAccount
    {
        public StudentAccount(string studentId, string fullName, string username,
            string passwordHash, string passwordSalt, int passwordIterations,
            string recoveryCodeHash = null, string recoveryCodeSalt = null, int recoveryCodeIterations = 0,
            DateTime? createdAtUtc = null)
        {
            if (string.IsNullOrWhiteSpace(studentId))
                throw new ArgumentException("Student ID is required.", "studentId");
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Full name is required.", "fullName");
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username is required.", "username");
            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("Password hash is required.", "passwordHash");
            if (string.IsNullOrWhiteSpace(passwordSalt))
                throw new ArgumentException("Password salt is required.", "passwordSalt");
            if (passwordIterations <= 0)
                throw new ArgumentOutOfRangeException("passwordIterations");

            StudentId = studentId.Trim();
            FullName = fullName.Trim();
            Username = username.Trim();
            PasswordHash = passwordHash;
            PasswordSalt = passwordSalt;
            PasswordIterations = passwordIterations;
            RecoveryCodeHash = recoveryCodeHash;
            RecoveryCodeSalt = recoveryCodeSalt;
            RecoveryCodeIterations = recoveryCodeIterations;
            CreatedAtUtc = createdAtUtc ?? DateTime.UtcNow;
        }

        public string StudentId { get; private set; }
        public string FullName { get; private set; }
        public string Username { get; private set; }
        public string PasswordHash { get; private set; }
        public string PasswordSalt { get; private set; }
        public int PasswordIterations { get; private set; }
        public string RecoveryCodeHash { get; private set; }
        public string RecoveryCodeSalt { get; private set; }
        public int RecoveryCodeIterations { get; private set; }
        public DateTime CreatedAtUtc { get; private set; }

        public void SetRecoveryCode(string hash, string salt, int iterations)
        {
            if (string.IsNullOrWhiteSpace(hash) || string.IsNullOrWhiteSpace(salt) || iterations <= 0)
                throw new ArgumentException("A valid recovery code hash is required.");

            RecoveryCodeHash = hash;
            RecoveryCodeSalt = salt;
            RecoveryCodeIterations = iterations;
        }

        public void UpdateCredentials(string passwordHash, string passwordSalt, int passwordIterations,
            string recoveryCodeHash, string recoveryCodeSalt, int recoveryCodeIterations)
        {
            if (string.IsNullOrWhiteSpace(passwordHash) || string.IsNullOrWhiteSpace(passwordSalt) ||
                passwordIterations <= 0)
                throw new ArgumentException("Valid password credentials are required.");

            PasswordHash = passwordHash;
            PasswordSalt = passwordSalt;
            PasswordIterations = passwordIterations;
            SetRecoveryCode(recoveryCodeHash, recoveryCodeSalt, recoveryCodeIterations);
        }
    }
}