using System;
using StudentTimeManagement.Domain.Enums;

namespace StudentTimeManagement.Domain.Entities
{
    public class Reminder
    {
        public string ReminderId { get; private set; }
        public string TaskId { get; private set; }
        public DateTime ReminderTime { get; private set; }
        public bool IsTriggered { get; private set; }
        public ReminderType Type { get; private set; }
        public string Note { get; private set; }

        public Reminder(
            string reminderId,
            string taskId,
            DateTime reminderTime,
            ReminderType type,
            string note)
        {
            if (string.IsNullOrWhiteSpace(reminderId))
                throw new ArgumentException("Reminder ID cannot be empty.", "reminderId");

            if (string.IsNullOrWhiteSpace(taskId))
                throw new ArgumentException("Task ID cannot be empty.", "taskId");

            if (!Enum.IsDefined(typeof(ReminderType), type))
                throw new ArgumentOutOfRangeException("type");

            ReminderId = reminderId;
            TaskId = taskId;
            ReminderTime = reminderTime;
            Type = type;
            Note = note == null ? string.Empty : note.Trim();
            IsTriggered = false;
        }

        public void MarkTriggered()
        {
            IsTriggered = true;
        }

        public bool IsDue(DateTime now)
        {
            return !IsTriggered && now >= ReminderTime;
        }

        public string GetMessage(string taskTitle)
        {
            string title = string.IsNullOrWhiteSpace(taskTitle)
                ? "your task"
                : taskTitle.Trim();

            if (Type == ReminderType.Custom && !string.IsNullOrWhiteSpace(Note))
                return title + ": " + Note;

            return "Reminder: " + title;
        }
    }
}
