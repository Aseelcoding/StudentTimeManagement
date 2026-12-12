using System;
using StudentTimeManagement.Application.Services;
using StudentTimeManagement.Domain.Entities;
using StudentTimeManagement.Domain.Enums;
using StudentTimeManagement.Tests.Common;
using Xunit;

namespace StudentTimeManagement.Tests.Application
{
    public class ReminderManagerTests
    {
        [Fact]
        public void ScheduleAutomaticReminders_ShouldUseTaskReminderLeadTime()
        {
            DateTime now = new DateTime(2026, 12, 12, 10, 0, 0);
            TaskItem task = CreateTask("task-1", now.AddHours(6));
            InMemoryStorage storage = new InMemoryStorage(new[] { task });
            ReminderManager manager = new ReminderManager(storage);

            int scheduled = manager.ScheduleAutomaticReminders("student-1");

            Assert.Equal(1, scheduled);
            Assert.Single(task.Reminders);
            Assert.Equal(now.AddHours(5), task.Reminders[0].ReminderTime);
            Assert.Equal(ReminderType.Automatic, task.Reminders[0].Type);
        }

        [Fact]
        public void ScheduleAutomaticReminders_ShouldNotCreateDuplicates()
        {
            DateTime now = new DateTime(2026, 12, 12, 10, 0, 0);
            TaskItem task = CreateTask("task-1", now.AddHours(6));
            InMemoryStorage storage = new InMemoryStorage(new[] { task });
            ReminderManager manager = new ReminderManager(storage);

            manager.ScheduleAutomaticReminders("student-1");
            int scheduledAgain = manager.ScheduleAutomaticReminders("student-1");

            Assert.Equal(0, scheduledAgain);
            Assert.Single(task.Reminders);
        }

        [Fact]
        public void ScheduleAutomaticReminders_ShouldRescheduleWhenDeadlineChanges()
        {
            DateTime now = new DateTime(2026, 12, 12, 10, 0, 0);
            TaskItem task = CreateTask("task-1", now.AddHours(6));
            InMemoryStorage storage = new InMemoryStorage(new[] { task });
            ReminderManager manager = new ReminderManager(storage);
            manager.ScheduleAutomaticReminders("student-1");

            task.Deadline = now.AddHours(8);
            int changed = manager.ScheduleAutomaticReminders("student-1");

            Assert.Equal(1, changed);
            Assert.Single(task.Reminders);
            Assert.Equal(now.AddHours(7), task.Reminders[0].ReminderTime);
        }

        [Fact]
        public void GetDueReminders_ShouldReturnEachReminderOnlyOnce()
        {
            DateTime now = new DateTime(2026, 12, 12, 10, 0, 0);
            TaskItem task = CreateTask("task-1", now.AddHours(1));
            task.AddReminder(new Reminder(
                "reminder-1",
                task.TaskId,
                now,
                ReminderType.Custom,
                "Start now"));
            InMemoryStorage storage = new InMemoryStorage(new[] { task });
            ReminderManager manager = new ReminderManager(storage);

            Assert.Single(manager.GetDueReminders("student-1", now));
            Assert.Empty(manager.GetDueReminders("student-1", now));
        }

        [Fact]
        public void GetDueReminders_ShouldIgnoreCompletedTasks()
        {
            DateTime now = DateTime.Now;
            TaskItem task = CreateTask("task-1", now.AddHours(1));
            task.ChangeStatus(TaskStatus.Completed);
            task.AddReminder(new Reminder(
                "reminder-1",
                task.TaskId,
                now.AddMinutes(-1),
                ReminderType.Custom,
                "Do not show"));
            ReminderManager manager =
                new ReminderManager(new InMemoryStorage(new[] { task }));

            Assert.Empty(manager.GetDueReminders("student-1", now));
        }

        [Fact]
        public void AddCustomReminder_ShouldPersistReminderForTask()
        {
            DateTime now = DateTime.Now;
            TaskItem task = CreateTask("task-1", now.AddDays(1));
            InMemoryStorage storage = new InMemoryStorage(new[] { task });
            ReminderManager manager = new ReminderManager(storage);

            Reminder reminder = manager.AddCustomReminder(
                "student-1", "task-1", now.AddHours(2), "Review instructions");

            Assert.Equal(ReminderType.Custom, reminder.Type);
            Assert.Equal("Review instructions", reminder.Note);
            Assert.Single(task.Reminders);
        }

        private static TaskItem CreateTask(string taskId, DateTime? deadline)
        {
            return new PersonalTask(
                taskId,
                "student-1",
                "Test task",
                string.Empty,
                deadline,
                Priority.Medium,
                "Personal",
                false);
        }
    }
}
