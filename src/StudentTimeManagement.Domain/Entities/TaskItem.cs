using System;
using System.Collections.Generic;
using StudentTimeManagement.Domain.Enums;
using StudentTimeManagement.Domain.Interfaces;

namespace StudentTimeManagement.Domain.Entities
{
    public abstract class TaskItem
    {
        private readonly List<Subtask> _subtasks;
        private readonly List<Reminder> _reminders;

        public string TaskId { get; private set; }
        public string OwnerId { get; private set; }

        private string _title;
        public string Title
        {
            get { return _title; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Task title cannot be empty.", "value");

                _title = value.Trim();
            }
        }

        public string Description { get; set; }
        public DateTime? Deadline { get; set; }

        private Priority _manualPriority;
        public Priority ManualPriority
        {
            get { return _manualPriority; }
            set
            {
                ValidatePriority(value);
                _manualPriority = value;
            }
        }

        public Priority CalculatedPriority { get; private set; }
        public bool IsPriorityAutomatic { get; private set; }
        public Priority EffectivePriority
        {
            get { return IsPriorityAutomatic ? CalculatedPriority : ManualPriority; }
        }
        public TaskStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }

        /// <summary>Restores the original creation time when loading or editing a task.</summary>
        public void PreserveCreationTimestamp(DateTime createdAt)
        {
            CreatedAt = createdAt;
        }

        public IReadOnlyList<Subtask> Subtasks
        {
            get { return _subtasks.AsReadOnly(); }
        }

        public IReadOnlyList<Reminder> Reminders
        {
            get { return _reminders.AsReadOnly(); }
        }

        public abstract Category Category { get; }

        public virtual TimeSpan ReminderLeadTime
        {
            get { return TimeSpan.FromHours(24); }
        }

        protected TaskItem(
            string taskId,
            string ownerId,
            string title,
            string description,
            DateTime? deadline,
            Priority manualPriority)
        {
            if (string.IsNullOrWhiteSpace(taskId))
                throw new ArgumentException("Task ID cannot be empty.", "taskId");

            if (string.IsNullOrWhiteSpace(ownerId))
                throw new ArgumentException("Owner ID cannot be empty.", "ownerId");

            TaskId = taskId;
            OwnerId = ownerId;
            Title = title;
            Description = description == null ? string.Empty : description.Trim();
            Deadline = deadline;
            ManualPriority = manualPriority;
            CalculatedPriority = Priority.Low;
            Status = TaskStatus.Pending;
            CreatedAt = DateTime.Now;
            _subtasks = new List<Subtask>();
            _reminders = new List<Reminder>();
        }

        protected TaskItem(
            string ownerId,
            string title,
            string description,
            DateTime? deadline)
            : this(
                Guid.NewGuid().ToString("N"),
                ownerId,
                title,
                description,
                deadline,
                Priority.Medium)
        {
        }

        public bool AddSubtask(Subtask subtask)
        {
            if (subtask == null)
                throw new ArgumentNullException("subtask");

            if (_subtasks.Exists(x => x.SubtaskId == subtask.SubtaskId))
                return false;

            _subtasks.Add(subtask);
            return true;
        }

        public bool AddSubtask(string title)
        {
            return AddSubtask(new Subtask(title));
        }

        public bool RemoveSubtask(string subtaskId)
        {
            Subtask existing = _subtasks.Find(x => x.SubtaskId == subtaskId);
            return existing != null && _subtasks.Remove(existing);
        }

        public bool SetSubtaskCompleted(string subtaskId, bool done)
        {
            Subtask subtask = _subtasks.Find(x => x.SubtaskId == subtaskId);
            if (subtask == null)
                return false;

            if (done)
                subtask.MarkDone();
            else
                subtask.MarkNotDone();

            return true;
        }

        public bool AddReminder(Reminder reminder)
        {
            if (reminder == null)
                throw new ArgumentNullException("reminder");

            if (reminder.TaskId != TaskId)
                throw new ArgumentException("Reminder belongs to a different task.", "reminder");

            if (_reminders.Exists(x => x.ReminderId == reminder.ReminderId))
                return false;

            _reminders.Add(reminder);
            return true;
        }

        public bool RemoveReminder(string reminderId)
        {
            Reminder existing = _reminders.Find(x => x.ReminderId == reminderId);
            return existing != null && _reminders.Remove(existing);
        }

        public double CalculateProgress()
        {
            if (_subtasks.Count == 0)
                return 0.0;

            int completed = _subtasks.FindAll(x => x.IsCompleted).Count;
            return (double)completed / _subtasks.Count * 100.0;
        }

        public bool IsOverdue(DateTime now)
        {
            return Status != TaskStatus.Completed
                && Deadline.HasValue
                && now > Deadline.Value;
        }

        public void UpdateCalculatedPriority(IPriorityCalculator calculator, DateTime now)
        {
            if (calculator == null)
                throw new ArgumentNullException("calculator");

            Priority calculated = calculator.CalculatePriority(this, now);
            ValidatePriority(calculated);
            CalculatedPriority = calculated;
        }

        public void SetPriorityMode(bool automatic)
        {
            IsPriorityAutomatic = automatic;
        }

        public void ChangeStatus(TaskStatus status)
        {
            if (!Enum.IsDefined(typeof(TaskStatus), status))
                throw new ArgumentOutOfRangeException("status");

            Status = status;
        }

        public abstract string GetDetails();

        private static void ValidatePriority(Priority priority)
        {
            if (!Enum.IsDefined(typeof(Priority), priority))
                throw new ArgumentOutOfRangeException("priority");
        }
    }
}
