using System;
using System.Collections.Generic;
using System.Linq;
using StudentTimeManagement.Application.Interfaces;
using StudentTimeManagement.Domain.Entities;
using StudentTimeManagement.Domain.Enums;

namespace StudentTimeManagement.Application.Services
{
    public sealed class ReminderManager
    {
        private readonly IStorage _storage;
        private readonly List<TaskItem> _tasks;

        public ReminderManager(IStorage storage)
        {
            if (storage == null)
                throw new ArgumentNullException("storage");

            _storage = storage;
            IList<TaskItem> loadedTasks = storage.LoadTasks();
            _tasks = loadedTasks == null
                ? new List<TaskItem>()
                : new List<TaskItem>(loadedTasks);
        }

        public int ScheduleAutomaticReminders(string ownerId)
        {
            ValidateOwnerId(ownerId);

            int changes = 0;

            foreach (TaskItem task in _tasks.Where(
                item => item.OwnerId == ownerId
                    && item.Status != TaskStatus.Completed
                    && item.Deadline.HasValue))
            {
                DateTime reminderTime = task.Deadline.Value - task.ReminderLeadTime;
                Reminder existing = task.Reminders.FirstOrDefault(
                    reminder => reminder.Type == ReminderType.Automatic);

                if (existing != null && existing.ReminderTime == reminderTime)
                    continue;

                if (existing != null)
                    task.RemoveReminder(existing.ReminderId);

                task.AddReminder(new Reminder(
                    Guid.NewGuid().ToString("N"),
                    task.TaskId,
                    reminderTime,
                    ReminderType.Automatic,
                    string.Empty));

                changes++;
            }

            if (changes > 0)
                Save();

            return changes;
        }

        public Reminder AddCustomReminder(
            string ownerId,
            string taskId,
            DateTime reminderTime,
            string note)
        {
            ValidateOwnerId(ownerId);

            TaskItem task = FindTask(ownerId, taskId);
            if (task == null)
                throw new InvalidOperationException("Task was not found.");

            Reminder reminder = new Reminder(
                Guid.NewGuid().ToString("N"),
                task.TaskId,
                reminderTime,
                ReminderType.Custom,
                note);

            task.AddReminder(reminder);
            Save();
            return reminder;
        }

        public IList<Reminder> GetDueReminders(string ownerId, DateTime now)
        {
            ValidateOwnerId(ownerId);

            List<Reminder> dueReminders = new List<Reminder>();

            foreach (TaskItem task in _tasks.Where(
                item => item.OwnerId == ownerId
                    && item.Status != TaskStatus.Completed))
            {
                foreach (Reminder reminder in task.Reminders)
                {
                    if (!reminder.IsDue(now))
                        continue;

                    dueReminders.Add(reminder);
                    reminder.MarkTriggered();
                }
            }

            if (dueReminders.Count > 0)
                Save();

            return dueReminders;
        }

        private TaskItem FindTask(string ownerId, string taskId)
        {
            if (string.IsNullOrWhiteSpace(taskId))
                throw new ArgumentException("Task ID cannot be empty.", "taskId");

            return _tasks.FirstOrDefault(
                task => task.OwnerId == ownerId && task.TaskId == taskId);
        }

        private void Save()
        {
            _storage.SaveTasks(new List<TaskItem>(_tasks));
        }

        private static void ValidateOwnerId(string ownerId)
        {
            if (string.IsNullOrWhiteSpace(ownerId))
                throw new ArgumentException("Owner ID cannot be empty.", "ownerId");
        }
    }
}
