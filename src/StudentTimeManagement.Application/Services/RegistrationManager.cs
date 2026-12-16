using System;
using System.Linq;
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

        public void Register(string studentId, string fullName, string username, string password)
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
            StudentAccount account = new StudentAccount(
                studentId.Trim(), fullName.Trim(), normalizedUsername,
                hash.Hash, hash.Salt, hash.Iterations);
            _users.Add(account);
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
}