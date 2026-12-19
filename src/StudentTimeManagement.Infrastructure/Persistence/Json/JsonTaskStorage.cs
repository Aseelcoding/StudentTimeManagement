using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Xml;
using StudentTimeManagement.Application.Interfaces;
using StudentTimeManagement.Domain.Entities;
using StudentTimeManagement.Domain.Enums;

namespace StudentTimeManagement.Infrastructure.Persistence.Json
{
    /// <summary>Stores the supported task types as explicit JSON records (no runtime type activation).</summary>
    public sealed class JsonTaskStorage : IStorage
    {
        private readonly string _path;
        private readonly string _backupPath;
        private readonly object _sync = new object();

        public JsonTaskStorage(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("A file path is required.", "path");
            _path = path;
            _backupPath = path + ".bak";
        }

        public IList<TaskItem> LoadTasks()
        {
            lock (_sync)
            {
                List<TaskRecord> records = ReadRecords();
                return records.Select(FromRecord).ToList();
            }
        }

        public void SaveTasks(IList<TaskItem> tasks)
        {
            if (tasks == null) throw new ArgumentNullException("tasks");
            lock (_sync)
            {
                List<TaskRecord> records = tasks.Select(ToRecord).ToList();
                string directory = Path.GetDirectoryName(_path);
                if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
                string temp = _path + ".tmp";
                DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(List<TaskRecord>));
                using (FileStream stream = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    serializer.WriteObject(stream, records);
                    stream.Flush(true);
                }
                if (!File.Exists(_path)) { File.Move(temp, _path); return; }
                if (new FileInfo(_path).Length == 0) { File.Delete(_path); File.Move(temp, _path); return; }
                if (File.Exists(_backupPath)) File.Delete(_backupPath);
                File.Replace(temp, _path, _backupPath);
            }
        }

        private List<TaskRecord> ReadRecords()
        {
            if (!File.Exists(_path))
            {
                if (File.Exists(_backupPath)) return RestoreBackup();
                return new List<TaskRecord>();
            }
            if (new FileInfo(_path).Length == 0)
            {
                if (File.Exists(_backupPath)) return RestoreBackup();
                return new List<TaskRecord>();
            }
            try
            {
                using (FileStream stream = File.OpenRead(_path))
                {
                    var serializer = new DataContractJsonSerializer(typeof(List<TaskRecord>));
                    List<TaskRecord> result = (List<TaskRecord>)serializer.ReadObject(stream);
                    return result ?? new List<TaskRecord>();
                }
            }
            catch (Exception ex) when (ex is SerializationException || ex is XmlException ||
                ex is FormatException || ex is EndOfStreamException || ex is InvalidDataException)
            {
                if (!File.Exists(_backupPath))
                    throw new InvalidDataException("Task data is corrupted and no backup is available. The original file was preserved.", ex);
                return RestoreBackup();
            }
        }

        private List<TaskRecord> RestoreBackup()
        {
            try
            {
                using (FileStream stream = File.OpenRead(_backupPath))
                {
                    var serializer = new DataContractJsonSerializer(typeof(List<TaskRecord>));
                    List<TaskRecord> records = (List<TaskRecord>)serializer.ReadObject(stream);
                    if (records == null) records = new List<TaskRecord>();
                    File.Copy(_backupPath, _path, true);
                    return records;
                }
            }
            catch (Exception ex) when (ex is SerializationException || ex is XmlException ||
                ex is FormatException || ex is EndOfStreamException || ex is InvalidDataException)
            {
                throw new InvalidDataException("Both task data and its backup are invalid. Both files were preserved.", ex);
            }
        }

        private static TaskRecord ToRecord(TaskItem task)
        {
            if (task == null) throw new InvalidDataException("Task collection contains a null task.");
            TaskRecord r = new TaskRecord
            {
                TaskId = task.TaskId, OwnerId = task.OwnerId, Title = task.Title,
                CreatedAt = task.CreatedAt,
                AutomaticPriority = task.IsPriorityAutomatic,
                Description = task.Description, Deadline = task.Deadline,
                ManualPriority = (int)task.ManualPriority, Status = (int)task.Status,
                Type = GetTypeName(task), Subtasks = task.Subtasks.Select(s => new SubtaskRecord
                { Id = s.SubtaskId, Title = s.Title, Done = s.IsCompleted }).ToList(),
                Reminders = task.Reminders.Select(x => new ReminderRecord
                { Id = x.ReminderId, TaskId = x.TaskId, Time = x.ReminderTime,
                  Type = (int)x.Type, Note = x.Note, Triggered = x.IsTriggered }).ToList()
            };
            AcademicTask academic = task as AcademicTask;
            WorkTask work = task as WorkTask;
            PersonalTask personal = task as PersonalTask;
            EventTask ev = task as EventTask;
            OrganisationalTask org = task as OrganisationalTask;
            if (academic != null) r.Detail1 = academic.CourseName;
            if (work != null) { r.Detail1 = work.Workplace; r.Time1 = work.ShiftStart; r.Time2 = work.ShiftEnd; }
            if (personal != null) { r.Detail1 = personal.ActivityType; r.Flag = personal.IsRecurring; }
            if (ev != null) { r.Detail1 = ev.Venue; r.Date1 = ev.StartTime; r.Date2 = ev.EndTime; }
            if (org != null) { r.Detail1 = org.OrganisationName; r.Detail2 = org.Role; }
            return r;
        }

        private static TaskItem FromRecord(TaskRecord r)
        {
            if (r == null || string.IsNullOrWhiteSpace(r.TaskId) || string.IsNullOrWhiteSpace(r.OwnerId))
                throw new InvalidDataException("Task JSON contains an invalid task record.");
            Priority priority = (Priority)r.ManualPriority;
            if (!Enum.IsDefined(typeof(Priority), priority)) throw new InvalidDataException("Invalid task priority.");
            DateTime? deadline = r.Deadline;
            TaskItem task;
            switch (r.Type)
            {
                case "Academic": task = new AcademicTask(r.TaskId,r.OwnerId,r.Title,r.Description,deadline,priority,r.Detail1); break;
                case "Work": task = new WorkTask(r.TaskId,r.OwnerId,r.Title,r.Description,deadline,priority,r.Detail1,r.Time1,r.Time2); break;
                case "Personal": task = new PersonalTask(r.TaskId,r.OwnerId,r.Title,r.Description,deadline,priority,r.Detail1,r.Flag); break;
                case "Event": task = new EventTask(r.TaskId,r.OwnerId,r.Title,r.Description,deadline,priority,r.Detail1,r.Date1,r.Date2); break;
                case "Organisational": task = new OrganisationalTask(r.TaskId,r.OwnerId,r.Title,r.Description,deadline,priority,r.Detail1,r.Detail2); break;
                default: throw new InvalidDataException("Unsupported task type: " + r.Type);
            }
            task.SetPriorityMode(r.AutomaticPriority);
            if (r.CreatedAt != DateTime.MinValue)
                task.PreserveCreationTimestamp(r.CreatedAt);
            TaskStatus status = (TaskStatus)r.Status;
            if (Enum.IsDefined(typeof(TaskStatus), status)) task.ChangeStatus(status);
            if (r.Subtasks != null)
                foreach (SubtaskRecord s in r.Subtasks)
                    if (s != null) { Subtask sub = new Subtask(s.Id,s.Title,s.Done); task.AddSubtask(sub); }
            if (r.Reminders != null)
                foreach (ReminderRecord x in r.Reminders)
                    if (x != null)
                    {
                        ReminderType type = (ReminderType)x.Type;
                        if (!Enum.IsDefined(typeof(ReminderType), type)) throw new InvalidDataException("Invalid reminder type.");
                        Reminder reminder = new Reminder(x.Id,x.TaskId,x.Time,type,x.Note);
                        if (x.Triggered) reminder.MarkTriggered();
                        task.AddReminder(reminder);
                    }
            return task;
        }

        private static string GetTypeName(TaskItem task)
        {
            if (task is AcademicTask) return "Academic";
            if (task is WorkTask) return "Work";
            if (task is PersonalTask) return "Personal";
            if (task is EventTask) return "Event";
            if (task is OrganisationalTask) return "Organisational";
            throw new InvalidDataException("Unsupported task type: " + task.GetType().FullName);
        }

        [DataContract] private sealed class TaskRecord
        {
            [DataMember(Order=1)] public string TaskId { get; set; }
            [DataMember(Order=2)] public string OwnerId { get; set; }
            [DataMember(Order=3)] public string Title { get; set; }
            [DataMember(Order=4)] public string Description { get; set; }
            [DataMember(Order=5, EmitDefaultValue=false)] public DateTime? Deadline { get; set; }
            [DataMember(Order=6)] public int ManualPriority { get; set; }
            [DataMember(Order=7)] public int Status { get; set; }
            [DataMember(Order=8)] public string Type { get; set; }
            [DataMember(Order=9, EmitDefaultValue=false)] public string Detail1 { get; set; }
            [DataMember(Order=10, EmitDefaultValue=false)] public string Detail2 { get; set; }
            [DataMember(Order=11)] public bool Flag { get; set; }
            [DataMember(Order=12)] public TimeSpan Time1 { get; set; }
            [DataMember(Order=13)] public TimeSpan Time2 { get; set; }
            [DataMember(Order=14)] public DateTime Date1 { get; set; }
            [DataMember(Order=15)] public DateTime Date2 { get; set; }
            [DataMember(Order=16)] public List<SubtaskRecord> Subtasks { get; set; }
            [DataMember(Order=17)] public List<ReminderRecord> Reminders { get; set; }
            [DataMember(Order=18, EmitDefaultValue=false)] public DateTime CreatedAt { get; set; }
            [DataMember(Order=19, EmitDefaultValue=false)] public bool AutomaticPriority { get; set; }
        }
        [DataContract] private sealed class SubtaskRecord
        {
            [DataMember(Order=1)] public string Id { get; set; }
            [DataMember(Order=2)] public string Title { get; set; }
            [DataMember(Order=3)] public bool Done { get; set; }
        }
        [DataContract] private sealed class ReminderRecord
        {
            [DataMember(Order=1)] public string Id { get; set; }
            [DataMember(Order=2)] public string TaskId { get; set; }
            [DataMember(Order=3)] public DateTime Time { get; set; }
            [DataMember(Order=4)] public int Type { get; set; }
            [DataMember(Order=5)] public string Note { get; set; }
            [DataMember(Order=6)] public bool Triggered { get; set; }
        }
    }
}