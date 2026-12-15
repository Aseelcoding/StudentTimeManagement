using System;

namespace StudentTimeManagement.Domain.Entities
{
    /// <summary>
    /// A registered student account. Student IDs are descriptive and are not unique keys.
    /// </summary>
    public sealed class StudentAccount
    {
        public StudentAccount(string studentId, string fullName, string username,
            string passwordHash, string passwordSalt, int passwordIterations)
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
        }

        public string StudentId { get; private set; }
        public string FullName { get; private set; }
        public string Username { get; private set; }
        public string PasswordHash { get; private set; }
        public string PasswordSalt { get; private set; }
        public int PasswordIterations { get; private set; }
    }
}