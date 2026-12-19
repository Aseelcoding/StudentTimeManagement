using System;
using System.Linq;
using StudentTimeManagement.Application.Services;
using StudentTimeManagement.Domain.Entities;
using StudentTimeManagement.Domain.Enums;
using StudentTimeManagement.Tests.Common;
using Xunit;

namespace StudentTimeManagement.Tests.Application
{
    public class TaskManagerTests
    {
        [Fact]
        public void AddTask_ShouldCalculatePriorityAndPersistTask()
        {
            DateTime now = new DateTime(2026, 12, 12, 10, 0, 0);
            InMemoryStorage storage = new InMemoryStorage();
            TaskManager manager = CreateManager(storage);
            TaskItem task = CreateTask("task-1", "student-1", now.AddHours(12));

            manager.AddTask(task, now);

            Assert.Single(manager.GetTasks("student-1"));
            Assert.Single(storage.LoadTasks());
            Assert.Equal(Priority.High, task.CalculatedPriority);
        }

        [Fact]
        public void AddTask_ShouldExposeCalculatedPriority_WhenAutomaticModeIsEnabled()
        {
            DateTime now = DateTime.Now;
            TaskManager manager = CreateManager(new InMemoryStorage());
            TaskItem task = CreateTask("automatic-task", "student-1", now.AddHours(12));
            task.SetPriorityMode(true);

            manager.AddTask(task, now);

            Assert.True(task.IsPriorityAutomatic);
            Assert.Equal(Priority.High, task.EffectivePriority);
        }

        [Fact]
        public void EffectivePriority_ShouldUseManualValue_WhenAutomaticModeIsDisabled()
        {
            DateTime now = DateTime.Now;
            TaskItem task = CreateTask("manual-task", "student-1", now.AddHours(12));
            task.SetPriorityMode(false);
            task.UpdateCalculatedPriority(new DeadlinePriorityCalculator(), now);

            Assert.Equal(Priority.Medium, task.EffectivePriority);
        }

        [Fact]
        public void AddTask_ShouldRejectDuplicateTaskId()
        {
            DateTime now = DateTime.Now;
            TaskManager manager = CreateManager(new InMemoryStorage());
            manager.AddTask(CreateTask("same-id", "student-1", now.AddDays(2)), now);

            Assert.Throws<InvalidOperationException>(
                () => manager.AddTask(
                    CreateTask("same-id", "student-2", now.AddDays(2)), now));
        }

        [Fact]
        public void GetTasks_ShouldReturnOnlyTasksOwnedByRequestedStudent()
        {
            DateTime now = DateTime.Now;
            TaskManager manager = CreateManager(new InMemoryStorage());
            manager.AddTask(CreateTask("task-1", "student-1", now.AddDays(1)), now);
            manager.AddTask(CreateTask("task-2", "student-2", now.AddDays(1)), now);

            Assert.Single(manager.GetTasks("student-1"));
            Assert.Equal("task-1", manager.GetTasks("student-1").Single().TaskId);
        }

        [Fact]
        public void DeleteTask_ShouldRemoveAndPersistTask()
        {
            DateTime now = DateTime.Now;
            InMemoryStorage storage = new InMemoryStorage();
            TaskManager manager = CreateManager(storage);
            manager.AddTask(CreateTask("task-1", "student-1", now.AddDays(1)), now);

            Assert.True(manager.DeleteTask("student-1", "task-1"));

            Assert.Empty(manager.GetTasks("student-1"));
            Assert.Empty(storage.LoadTasks());
        }

        [Fact]
        public void ChangeTaskStatus_ShouldUpdateAndPersistStatus()
        {
            DateTime now = DateTime.Now;
            InMemoryStorage storage = new InMemoryStorage();
            TaskManager manager = CreateManager(storage);
            manager.AddTask(CreateTask("task-1", "student-1", now.AddDays(1)), now);

            Assert.True(manager.ChangeTaskStatus(
                "student-1", "task-1", TaskStatus.Completed));

            Assert.Equal(
                TaskStatus.Completed,
                manager.GetTaskById("student-1", "task-1").Status);
        }

        [Fact]
        public void UpdateTask_ShouldReplaceExistingTaskAndRecalculatePriority()
        {
            DateTime now = new DateTime(2026, 12, 12, 10, 0, 0);
            TaskManager manager = CreateManager(new InMemoryStorage());
            TaskItem original = CreateTask("task-1", "student-1", now.AddDays(5));
            manager.AddTask(original, now);

            TaskItem updated = CreateTask("task-1", "student-1", now.AddHours(3));
            updated.Title = "Updated title";

            Assert.True(manager.UpdateTask(updated, now));

            Assert.Equal("Updated title",
                manager.GetTaskById("student-1", "task-1").Title);
            Assert.Equal(Priority.High, updated.CalculatedPriority);
        }

        private static TaskManager CreateManager(InMemoryStorage storage)
        {
            return new TaskManager(storage, new DeadlinePriorityCalculator());
        }

        private static TaskItem CreateTask(
            string taskId,
            string ownerId,
            DateTime? deadline)
        {
            return new PersonalTask(
                taskId,
                ownerId,
                "Test task",
                string.Empty,
                deadline,
                Priority.Medium,
                "Personal",
                false);
        }
    }
}
