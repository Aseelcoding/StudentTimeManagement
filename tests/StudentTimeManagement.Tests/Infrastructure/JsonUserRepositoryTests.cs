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
        public void GetAll_WhenFileIsMissing_ReturnsEmptyCollection()
        {
            string directory = CreateTemporaryDirectory();

            try
            {
                JsonUserRepository repository =
                    new JsonUserRepository(Path.Combine(directory, "users.json"));

                Assert.Empty(repository.GetAll());
            }
            finally
            {
                DeleteTemporaryDirectory(directory);
            }
        }

        [Fact]
        public void GetAll_WhenFileIsEmpty_ReturnsEmptyCollection()
        {
            string directory = CreateTemporaryDirectory();
            string filePath = Path.Combine(directory, "users.json");

            try
            {
                File.WriteAllText(filePath, string.Empty);
                JsonUserRepository repository = new JsonUserRepository(filePath);

                Assert.Empty(repository.GetAll());

                repository.Add(CreateAccount("123", "empty-file-user"));
                Assert.Single(repository.GetAll());
            }
            finally
            {
                DeleteTemporaryDirectory(directory);
            }
        }

        [Fact]
        public void Add_PersistsAccounts_AndAllowsRepeatedStudentIds()
        {
            string directory = CreateTemporaryDirectory();
            string filePath = Path.Combine(directory, "users.json");

            try
            {
                JsonUserRepository repository = new JsonUserRepository(filePath);
                repository.Add(CreateAccount("123", "first"));
                repository.Add(CreateAccount("123", "second"));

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
                DeleteTemporaryDirectory(directory);
            }
        }

        [Fact]
        public void Add_RejectsDuplicateUsername()
        {
            string directory = CreateTemporaryDirectory();
            string filePath = Path.Combine(directory, "users.json");

            try
            {
                JsonUserRepository repository = new JsonUserRepository(filePath);
                repository.Add(CreateAccount("123", "unique"));

                Assert.Throws<InvalidOperationException>(() =>
                    repository.Add(CreateAccount("456", "UNIQUE")));
            }
            finally
            {
                DeleteTemporaryDirectory(directory);
            }
        }

        [Fact]
        public void GetAll_WhenPrimaryFileIsCorrupted_RestoresLastValidBackup()
        {
            string directory = CreateTemporaryDirectory();
            string filePath = Path.Combine(directory, "users.json");
            string backupPath = filePath + ".bak";

            try
            {
                JsonUserRepository repository = new JsonUserRepository(filePath);
                repository.Add(CreateAccount("123", "first"));
                repository.Add(CreateAccount("456", "second"));

                Assert.True(File.Exists(backupPath));
                File.WriteAllText(filePath, "{ this is not valid json");

                var recoveredAccounts = repository.GetAll();

                Assert.Single(recoveredAccounts);
                Assert.Equal("first", recoveredAccounts[0].Username);

                // Recovery also repairs the primary file so subsequent reads work.
                Assert.Single(new JsonUserRepository(filePath).GetAll());
                Assert.Equal("first", new JsonUserRepository(filePath).GetAll()[0].Username);
            }
            finally
            {
                DeleteTemporaryDirectory(directory);
            }
        }

        [Fact]
        public void GetAll_WhenPrimaryIsCorruptedAndNoBackupExists_ThrowsAndPreservesOriginal()
        {
            string directory = CreateTemporaryDirectory();
            string filePath = Path.Combine(directory, "users.json");
            const string corruptedContent = "{ invalid json that must be preserved";

            try
            {
                File.WriteAllText(filePath, corruptedContent);
                JsonUserRepository repository = new JsonUserRepository(filePath);

                Assert.Throws<InvalidDataException>(() => repository.GetAll());
                Assert.Equal(corruptedContent, File.ReadAllText(filePath));
            }
            finally
            {
                DeleteTemporaryDirectory(directory);
            }
        }

        [Fact]
        public void GetAll_WhenPrimaryIsMissing_RestoresExistingBackup()
        {
            string directory = CreateTemporaryDirectory();
            string filePath = Path.Combine(directory, "users.json");

            try
            {
                JsonUserRepository repository = new JsonUserRepository(filePath);
                repository.Add(CreateAccount("123", "first"));
                repository.Add(CreateAccount("456", "second"));

                File.Delete(filePath);

                var recovered = new JsonUserRepository(filePath).GetAll();

                Assert.Single(recovered);
                Assert.Equal("first", recovered[0].Username);
                Assert.True(File.Exists(filePath));
            }
            finally
            {
                DeleteTemporaryDirectory(directory);
            }
        }

        private static StudentAccount CreateAccount(string studentId, string username)
        {
            return new StudentAccount(
                studentId, "Test Student", username, "test-hash", "test-salt", 600000);
        }

        private static string CreateTemporaryDirectory()
        {
            string directory = Path.Combine(
                Path.GetTempPath(),
                "StudentTimeManagementTests",
                Guid.NewGuid().ToString("N"));

            Directory.CreateDirectory(directory);
            return directory;
        }

        private static void DeleteTemporaryDirectory(string directory)
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, true);
        }
    }
}