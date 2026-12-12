using System;
using StudentTimeManagement.Application.Services;
using StudentTimeManagement.Domain.Entities;
using StudentTimeManagement.Domain.Enums;
using Xunit;

namespace StudentTimeManagement.Tests.Application
{
    public class DeadlinePriorityCalculatorTests
    {
        private readonly DeadlinePriorityCalculator _calculator =
            new DeadlinePriorityCalculator();

        [Fact]
        public void CalculatePriority_ShouldReturnHigh_WhenDeadlineIsWithin24Hours()
        {
            DateTime now = new DateTime(2026, 12, 12, 10, 0, 0);
            TaskItem task = CreateTask(now.AddHours(24));

            Assert.Equal(Priority.High, _calculator.CalculatePriority(task, now));
        }

        [Fact]
        public void CalculatePriority_ShouldReturnMedium_WhenDeadlineIsWithin72Hours()
        {
            DateTime now = new DateTime(2026, 12, 12, 10, 0, 0);
            TaskItem task = CreateTask(now.AddHours(48));

            Assert.Equal(Priority.Medium, _calculator.CalculatePriority(task, now));
        }

        [Fact]
        public void CalculatePriority_ShouldReturnLow_WhenDeadlineIsMoreThan72HoursAway()
        {
            DateTime now = new DateTime(2026, 12, 12, 10, 0, 0);
            TaskItem task = CreateTask(now.AddHours(73));

            Assert.Equal(Priority.Low, _calculator.CalculatePriority(task, now));
        }

        [Fact]
        public void CalculatePriority_ShouldReturnHigh_WhenTaskIsOverdue()
        {
            DateTime now = new DateTime(2026, 12, 12, 10, 0, 0);
            TaskItem task = CreateTask(now.AddMinutes(-1));

            Assert.Equal(Priority.High, _calculator.CalculatePriority(task, now));
        }

        [Fact]
        public void CalculatePriority_ShouldReturnLow_WhenTaskHasNoDeadline()
        {
            DateTime now = new DateTime(2026, 12, 12, 10, 0, 0);
            TaskItem task = CreateTask(null);

            Assert.Equal(Priority.Low, _calculator.CalculatePriority(task, now));
        }

        [Fact]
        public void CalculatePriority_ShouldReturnLow_WhenTaskIsCompleted()
        {
            DateTime now = new DateTime(2026, 12, 12, 10, 0, 0);
            TaskItem task = CreateTask(now.AddHours(2));
            task.ChangeStatus(TaskStatus.Completed);

            Assert.Equal(Priority.Low, _calculator.CalculatePriority(task, now));
        }

        [Fact]
        public void CalculatePriority_ShouldRejectNullTask()
        {
            Assert.Throws<ArgumentNullException>(
                () => _calculator.CalculatePriority(null, DateTime.Now));
        }

        private static TaskItem CreateTask(DateTime? deadline)
        {
            return new PersonalTask(
                Guid.NewGuid().ToString("N"),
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
