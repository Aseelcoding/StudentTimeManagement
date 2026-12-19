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
                return new PasswordHashResult("hash", "salt", 600000);
            }
        }
    }
}