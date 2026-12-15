using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using StudentTimeManagement.Application.Interfaces;
using StudentTimeManagement.Domain.Entities;

namespace StudentTimeManagement.Infrastructure.Persistence.Json
{
    /// <summary>Persists account records in a separate users.json file.</summary>
    public sealed class JsonUserRepository : IUserRepository
    {
        private readonly string _filePath;
        private readonly object _sync = new object();

        public JsonUserRepository(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("A file path is required.", "filePath");
            _filePath = filePath;
        }

        public IList<StudentAccount> GetAll()
        {
            lock (_sync)
            {
                return ReadRecords().Select(ToAccount).ToList();
            }
        }

        public void Add(StudentAccount account)
        {
            if (account == null) throw new ArgumentNullException("account");

            lock (_sync)
            {
                List<AccountRecord> records = ReadRecords();
                if (records.Any(r => string.Equals(r.Username, account.Username,
                    StringComparison.OrdinalIgnoreCase)))
                    throw new InvalidOperationException("This username is already registered.");

                records.Add(new AccountRecord
                {
                    StudentId = account.StudentId,
                    FullName = account.FullName,
                    Username = account.Username,
                    PasswordHash = account.PasswordHash,
                    PasswordSalt = account.PasswordSalt,
                    PasswordIterations = account.PasswordIterations
                });
                WriteRecords(records);
            }
        }

        private List<AccountRecord> ReadRecords()
        {
            if (!File.Exists(_filePath)) return new List<AccountRecord>();
            using (FileStream stream = File.OpenRead(_filePath))
            {
                if (stream.Length == 0) return new List<AccountRecord>();
                DataContractJsonSerializer serializer =
                    new DataContractJsonSerializer(typeof(List<AccountRecord>));
                return (List<AccountRecord>)serializer.ReadObject(stream)
                    ?? new List<AccountRecord>();
            }
        }

        private void WriteRecords(List<AccountRecord> records)
        {
            string directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

            string temporaryPath = _filePath + ".tmp";
            DataContractJsonSerializer serializer =
                new DataContractJsonSerializer(typeof(List<AccountRecord>));
            using (FileStream stream = new FileStream(temporaryPath, FileMode.Create,
                FileAccess.Write, FileShare.None))
            {
                serializer.WriteObject(stream, records);
                stream.Flush(true);
            }

            if (File.Exists(_filePath))
            {
                string backupPath = _filePath + ".bak";
                if (File.Exists(backupPath)) File.Delete(backupPath);
                File.Replace(temporaryPath, _filePath, backupPath);
                if (File.Exists(backupPath)) File.Delete(backupPath);
            }
            else
            {
                File.Move(temporaryPath, _filePath);
            }
        }

        private static StudentAccount ToAccount(AccountRecord record)
        {
            return new StudentAccount(record.StudentId, record.FullName, record.Username,
                record.PasswordHash, record.PasswordSalt, record.PasswordIterations);
        }

        [DataContract]
        private sealed class AccountRecord
        {
            [DataMember(Order = 1)] public string StudentId { get; set; }
            [DataMember(Order = 2)] public string FullName { get; set; }
            [DataMember(Order = 3)] public string Username { get; set; }
            [DataMember(Order = 4)] public string PasswordHash { get; set; }
            [DataMember(Order = 5)] public string PasswordSalt { get; set; }
            [DataMember(Order = 6)] public int PasswordIterations { get; set; }
        }
    }
}