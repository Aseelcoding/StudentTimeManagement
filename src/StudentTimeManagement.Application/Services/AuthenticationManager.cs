using System;
using System.Linq;
using StudentTimeManagement.Application.Interfaces;
using StudentTimeManagement.Domain.Entities;

namespace StudentTimeManagement.Application.Services
{
    public interface IPasswordVerifier
    {
        bool Verify(string password, string passwordHash, string passwordSalt, int iterations);
    }

    public sealed class AuthenticationManager
    {
        private readonly IUserRepository _users;
        private readonly IPasswordVerifier _verifier;

        public AuthenticationManager(IUserRepository users, IPasswordVerifier verifier)
        {
            _users = users ?? throw new ArgumentNullException("users");
            _verifier = verifier ?? throw new ArgumentNullException("verifier");
        }

        public StudentAccount Authenticate(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return null;

            StudentAccount account = _users.GetAll().FirstOrDefault(
                x => string.Equals(x.Username, username.Trim(), StringComparison.OrdinalIgnoreCase));

            if (account == null)
                return null;

            return _verifier.Verify(password, account.PasswordHash,
                account.PasswordSalt, account.PasswordIterations) ? account : null;
        }
    }
}