using System;
using System.IO;
using StudentTimeManagement.Domain.Entities;
using StudentTimeManagement.Infrastructure.Persistence.Json;
using Xunit;

namespace StudentTimeManagement.Tests.Infrastructure
{
    public class JsonUserRepositoryTests
    {
        [Fact]
        public void Add_PersistsAccounts_AndAllowsRepeatedStudentIds()
        {
            string directory = Path.Combine(Path.GetTempPath(),
                "StudentTimeManagementTests", Guid.NewGuid().ToString("N"));
            string filePath = Path.Combine(directory, "users.json");

            try
            {
                JsonUserRepository repository = new JsonUserRepository(filePath);
                repository.Add(new StudentAccount("123", "First Student", "first",
                    "hash-one", "salt-one", 600000));
                repository.Add(new StudentAccount("123", "Second Student", "second",
                    "hash-two", "salt-two", 600000));

                JsonUserRepository reopenedRepository = new JsonUserRepository(filePath);
                var accounts = reopenedRepository.GetAll();

                Assert.Equal(2, accounts.Count);
                Assert.Equal("123", accounts[0].StudentId);
                Assert.Equal("123", accounts[1].StudentId);
                Assert.Equal("first", accounts[0].Username);
                Assert.Equal("second", accounts[1].Username);
            }
            finally
            {
                if (Directory.Exists(directory))
                    Directory.Delete(directory, true);
            }
        }

        [Fact]
        public void Add_RejectsDuplicateUsername()
        {
            string directory = Path.Combine(Path.GetTempPath(),
                "StudentTimeManagementTests", Guid.NewGuid().ToString("N"));
            string filePath = Path.Combine(directory, "users.json");

            try
            {
                JsonUserRepository repository = new JsonUserRepository(filePath);
                repository.Add(new StudentAccount("123", "Student", "unique",
                    "hash", "salt", 600000));

                Assert.Throws<InvalidOperationException>(() =>
                    repository.Add(new StudentAccount("456", "Another Student", "UNIQUE",
                        "other-hash", "other-salt", 600000)));
            }
            finally
            {
                if (Directory.Exists(directory))
                    Directory.Delete(directory, true);
            }
        }
    }
}