using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Xml;
using StudentTimeManagement.Application.Interfaces;
using StudentTimeManagement.Domain.Entities;

namespace StudentTimeManagement.Infrastructure.Persistence.Json
{
    /// <summary>
    /// Persists account records in users.json and retains the previous valid
    /// version in users.json.bak for recovery.
    /// </summary>
    public sealed class JsonUserRepository : IUserRepository
    {
        private readonly string _filePath;
        private readonly string _backupPath;
        private readonly object _sync = new object();

        public JsonUserRepository(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("A file path is required.", "filePath");

            _filePath = filePath;
            _backupPath = filePath + ".bak";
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
            if (account == null)
                throw new ArgumentNullException("account");

            lock (_sync)
            {
                List<AccountRecord> records = ReadRecords();

                if (records.Any(r => string.Equals(
                    r.Username, account.Username, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new InvalidOperationException("This username is already registered.");
                }

                records.Add(new AccountRecord
                {
                    StudentId = account.StudentId,
                    FullName = account.FullName,
                    Username = account.Username,
                    PasswordHash = account.PasswordHash,
                    PasswordSalt = account.PasswordSalt,
                    PasswordIterations = account.PasswordIterations,
                    RecoveryCodeHash = account.RecoveryCodeHash,
                    RecoveryCodeSalt = account.RecoveryCodeSalt,
                    RecoveryCodeIterations = account.RecoveryCodeIterations,
                    CreatedAtUtc = account.CreatedAtUtc
                });

                WriteRecords(records);
            }
        }

        public void Update(StudentAccount account)
        {
            if (account == null)
                throw new ArgumentNullException("account");

            lock (_sync)
            {
                List<AccountRecord> records = ReadRecords();
                AccountRecord record = records.FirstOrDefault(r =>
                    string.Equals(r.Username, account.Username, StringComparison.OrdinalIgnoreCase));

                if (record == null)
                    throw new InvalidOperationException("The account could not be found.");

                record.PasswordHash = account.PasswordHash;
                record.PasswordSalt = account.PasswordSalt;
                record.PasswordIterations = account.PasswordIterations;
                record.RecoveryCodeHash = account.RecoveryCodeHash;
                record.RecoveryCodeSalt = account.RecoveryCodeSalt;
                record.RecoveryCodeIterations = account.RecoveryCodeIterations;
                WriteRecords(records);
            }
        }

        private List<AccountRecord> ReadRecords()
        {
            if (!File.Exists(_filePath))
            {
                if (File.Exists(_backupPath))
                    return RecoverFromBackup(new FileNotFoundException(
                        "The primary users file is missing.", _filePath));

                return new List<AccountRecord>();
            }

            // A zero-byte primary file can be an interrupted write. Prefer the
            // retained backup when one is available; otherwise treat it as a
            // new, empty store.
            if (new FileInfo(_filePath).Length == 0)
            {
                if (File.Exists(_backupPath))
                    return RecoverFromBackup(new SerializationException(
                        "The primary users file is empty."));

                return new List<AccountRecord>();
            }

            try
            {
                return DeserializeRecords(_filePath);
            }
            catch (Exception ex) when (IsDataCorruptionException(ex))
            {
                return RecoverFromBackup(ex);
            }
        }

        private List<AccountRecord> RecoverFromBackup(Exception primaryError)
        {
            if (!File.Exists(_backupPath))
            {
                throw new InvalidDataException(
                    "The users.json file is invalid and no backup is available. " +
                    "The original file has been preserved.",
                    primaryError);
            }

            List<AccountRecord> backupRecords;

            try
            {
                backupRecords = DeserializeRecords(_backupPath);
            }
            catch (Exception backupError) when (IsDataCorruptionException(backupError))
            {
                throw new InvalidDataException(
                    "Both users.json and users.json.bak are invalid. " +
                    "Both files have been preserved for manual recovery.",
                    new AggregateException(primaryError, backupError));
            }

            string directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            File.Copy(_backupPath, _filePath, true);
            return backupRecords;
        }

        private static List<AccountRecord> DeserializeRecords(string path)
        {
            using (FileStream stream = File.OpenRead(path))
            {
                if (stream.Length == 0)
                    return new List<AccountRecord>();

                DataContractJsonSerializer serializer =
                    new DataContractJsonSerializer(typeof(List<AccountRecord>));

                List<AccountRecord> records =
                    (List<AccountRecord>)serializer.ReadObject(stream);

                if (records == null)
                    return new List<AccountRecord>();

                foreach (AccountRecord record in records)
                {
                    if (record == null ||
                        string.IsNullOrWhiteSpace(record.StudentId) ||
                        string.IsNullOrWhiteSpace(record.FullName) ||
                        string.IsNullOrWhiteSpace(record.Username) ||
                        string.IsNullOrWhiteSpace(record.PasswordHash) ||
                        string.IsNullOrWhiteSpace(record.PasswordSalt) ||
                        record.PasswordIterations <= 0)
                    {
                        throw new SerializationException(
                            "The users file contains an incomplete account record.");
                    }
                }

                return records;
            }
        }

        private static bool IsDataCorruptionException(Exception exception)
        {
            return exception is SerializationException ||
                   exception is XmlException ||
                   exception is FormatException ||
                   exception is InvalidDataException ||
                   exception is EndOfStreamException;
        }

        private void WriteRecords(List<AccountRecord> records)
        {
            string directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            string temporaryPath = _filePath + ".tmp";
            DataContractJsonSerializer serializer =
                new DataContractJsonSerializer(typeof(List<AccountRecord>));

            using (FileStream stream = new FileStream(
                temporaryPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                serializer.WriteObject(stream, records);
                stream.Flush(true);
            }

            if (!File.Exists(_filePath))
            {
                File.Move(temporaryPath, _filePath);
                return;
            }

            // There is no useful data to back up in an empty file.
            if (new FileInfo(_filePath).Length == 0)
            {
                File.Delete(_filePath);
                File.Move(temporaryPath, _filePath);
                return;
            }

            // ReadRecords() has already validated or restored the current file.
            // Replace it atomically and retain the previous valid version.
            if (File.Exists(_backupPath))
                File.Delete(_backupPath);

            File.Replace(temporaryPath, _filePath, _backupPath);
        }

        private static StudentAccount ToAccount(AccountRecord record)
        {
            return new StudentAccount(
                record.StudentId,
                record.FullName,
                record.Username,
                record.PasswordHash,
                record.PasswordSalt,
                record.PasswordIterations,
                record.RecoveryCodeHash,
                record.RecoveryCodeSalt,
                record.RecoveryCodeIterations,
                record.CreatedAtUtc == DateTime.MinValue ? (DateTime?)null : record.CreatedAtUtc);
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
            [DataMember(Order = 7, EmitDefaultValue = false)] public string RecoveryCodeHash { get; set; }
            [DataMember(Order = 8, EmitDefaultValue = false)] public string RecoveryCodeSalt { get; set; }
            [DataMember(Order = 9, EmitDefaultValue = false)] public int RecoveryCodeIterations { get; set; }
            [DataMember(Order = 10)] public DateTime CreatedAtUtc { get; set; }
        }
    }
}