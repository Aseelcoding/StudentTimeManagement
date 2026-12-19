using System;
using System.Collections.Generic;
using System.Linq;
using StudentTimeManagement.Application.Interfaces;
using StudentTimeManagement.Application.Services;
using StudentTimeManagement.Domain.Entities;
using Xunit;

namespace StudentTimeManagement.Tests.Application
{
    public class RegistrationManagerTests
    {
        [Fact]
        public void Register_AllowsDuplicateStudentIds_WhenUsernamesDiffer()
        {
            InMemoryUsers repository = new InMemoryUsers();
            RegistrationManager manager = new RegistrationManager(repository, new FakeHasher());

            manager.Register("123", "First Student", "first", "password123");
            manager.Register("123", "Second Student", "second", "password123");

            Assert.Equal(2, repository.Items.Count);
        }

        [Fact]
        public void Register_RejectsDuplicateUsername_RegardlessOfCase()
        {
            RegistrationManager manager = new RegistrationManager(new InMemoryUsers(), new FakeHasher());
            manager.Register("123", "First Student", "Sulaiman", "password123");

            Assert.Throws<InvalidOperationException>(() =>
                manager.Register("456", "Second Student", "sulaiman", "password123"));
        }

        [Fact]
        public void ResetPassword_ChangesPassword_AndRotatesRecoveryCode()
        {
            InMemoryUsers repository = new InMemoryUsers();
            RegistrationManager registration = new RegistrationManager(repository, new FakeHasher());
            string recoveryCode = registration.Register("123", "Student", "user", "oldpassword");

            PasswordRecoveryManager recovery =
                new PasswordRecoveryManager(repository, new FakeHasher(), new FakeVerifier());

            string replacementCode = recovery.ResetPassword("user", recoveryCode, "newpassword");

            Assert.NotNull(replacementCode);
            Assert.Equal("newpassword", repository.Items[0].PasswordHash);
            Assert.Null(recovery.ResetPassword("user", recoveryCode, "anotherpass"));
            Assert.NotNull(recovery.ResetPassword("user", replacementCode, "anotherpass"));
        }

        [Theory]
        [InlineData("")]
        [InlineData("short")]
        public void Register_RejectsInvalidPassword(string password)
        {
            RegistrationManager manager = new RegistrationManager(new InMemoryUsers(), new FakeHasher());
            Assert.Throws<ArgumentException>(() =>
                manager.Register("123", "Student", "user", password));
        }

        private sealed class InMemoryUsers : IUserRepository
        {
            public List<StudentAccount> Items { get; } = new List<StudentAccount>();
            public IList<StudentAccount> GetAll() { return Items.ToList(); }
            public void Add(StudentAccount account) { Items.Add(account); }
            public void Update(StudentAccount account)
            {
                int index = Items.FindIndex(item =>
                    string.Equals(item.Username, account.Username, StringComparison.OrdinalIgnoreCase));
                if (index >= 0)
                    Items[index] = account;
            }
        }

        private sealed class FakeHasher : IPasswordHasher
        {
            public PasswordHashResult Hash(string password)
            {
                return new PasswordHashResult(password, "salt", 600000);
            }
        }

        private sealed class FakeVerifier : IPasswordVerifier
        {
            public bool Verify(string password, string passwordHash, string passwordSalt, int iterations)
            {
                return string.Equals(password, passwordHash, StringComparison.Ordinal);
            }
        }
    }
}