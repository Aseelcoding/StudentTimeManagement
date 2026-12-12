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

        public ReminderManager(IStorage storage)
        {
            if (storage == null)
                throw new ArgumentNullException("storage");

            _storage = storage;
        }

        public int ScheduleAutomaticReminders(string ownerId)
        {
            ValidateOwnerId(ownerId);
            List<TaskItem> tasks = LoadTasks();
            int changes = 0;

            foreach (TaskItem task in tasks.Where(item => item.OwnerId == ownerId))
            {
                Reminder existing = task.Reminders.FirstOrDefault(
                    reminder => reminder.Type == ReminderType.Automatic);

                if (task.Status == TaskStatus.Completed || !task.Deadline.HasValue)
                {
                    if (existing != null)
                    {
                        task.RemoveReminder(existing.ReminderId);
                        changes++;
                    }

                    continue;
                }

                DateTime reminderTime = task.Deadline.Value - task.ReminderLeadTime;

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
                _storage.SaveTasks(tasks);

            return changes;
        }

        public Reminder AddCustomReminder(
            string ownerId,
            string taskId,
            DateTime reminderTime,
            string note)
        {
            ValidateOwnerId(ownerId);
            List<TaskItem> tasks = LoadTasks();
            TaskItem task = FindTask(tasks, ownerId, taskId);

            if (task == null)
                throw new InvalidOperationException("Task was not found.");

            Reminder reminder = new Reminder(
                Guid.NewGuid().ToString("N"),
                task.TaskId,
                reminderTime,
                ReminderType.Custom,
                note);

            task.AddReminder(reminder);
            _storage.SaveTasks(tasks);
            return reminder;
        }

        public IList<Reminder> GetDueReminders(string ownerId, DateTime now)
        {
            ValidateOwnerId(ownerId);
            List<TaskItem> tasks = LoadTasks();
            List<Reminder> dueReminders = new List<Reminder>();

            foreach (TaskItem task in tasks.Where(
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
                _storage.SaveTasks(tasks);

            return dueReminders;
        }

        private List<TaskItem> LoadTasks()
        {
            IList<TaskItem> loadedTasks = _storage.LoadTasks();
            return loadedTasks == null
                ? new List<TaskItem>()
                : new List<TaskItem>(loadedTasks);
        }

        private static TaskItem FindTask(
            IList<TaskItem> tasks,
            string ownerId,
            string taskId)
        {
            if (string.IsNullOrWhiteSpace(taskId))
                throw new ArgumentException("Task ID cannot be empty.", "taskId");

            return tasks.FirstOrDefault(
                task => task.OwnerId == ownerId && task.TaskId == taskId);
        }

        private static void ValidateOwnerId(string ownerId)
        {
            if (string.IsNullOrWhiteSpace(ownerId))
                throw new ArgumentException("Owner ID cannot be empty.", "ownerId");
        }
    }
}
