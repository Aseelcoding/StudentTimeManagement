using System;
using System.Collections.Generic;
using System.IO;
using StudentTimeManagement.Domain.Entities;
using StudentTimeManagement.Domain.Enums;
using StudentTimeManagement.Infrastructure.Persistence.Json;
using Xunit;

namespace StudentTimeManagement.Tests.Infrastructure
{
    public class JsonTaskStorageTests
    {
        [Fact]
        public void SaveAndLoad_PreservesTaskCreationTimeAndPriorityMode()
        {
            string directory = CreateTemporaryDirectory();
            string filePath = Path.Combine(directory, "tasks.json");
            DateTime createdAt = new DateTime(2026, 12, 10, 8, 30, 0, DateTimeKind.Local);

            try
            {
                AcademicTask original = new AcademicTask(
                    "task-1",
                    "student@example.com",
                    "Prepare assignment",
                    "Review the project requirements",
                    DateTime.Now.AddDays(2),
                    Priority.Medium,
                    "Software Engineering");

                original.PreserveCreationTimestamp(createdAt);
                original.SetPriorityMode(true);
                original.ChangeStatus(TaskStatus.InProgress);
                original.AddSubtask("Review the rubric");
                original.AddSubtask("Prepare the report");

                JsonTaskStorage storage = new JsonTaskStorage(filePath);
                storage.SaveTasks(new List<TaskItem> { original });

                IList<TaskItem> loadedTasks = new JsonTaskStorage(filePath).LoadTasks();

                TaskItem loaded = Assert.Single(loadedTasks);
                Assert.Equal(original.TaskId, loaded.TaskId);
                Assert.Equal(original.OwnerId, loaded.OwnerId);
                Assert.Equal(createdAt, loaded.CreatedAt);
                Assert.True(loaded.IsPriorityAutomatic);
                Assert.Equal(TaskStatus.InProgress, loaded.Status);
                Assert.Equal(2, loaded.Subtasks.Count);
                Assert.Equal("Software Engineering", Assert.IsType<AcademicTask>(loaded).CourseName);
            }
            finally
            {
                DeleteTemporaryDirectory(directory);
            }
        }

        [Fact]
        public void LoadTasks_WhenFileDoesNotExist_ReturnsEmptyCollection()
        {
            string directory = CreateTemporaryDirectory();

            try
            {
                JsonTaskStorage storage = new JsonTaskStorage(
                    Path.Combine(directory, "missing-tasks.json"));

                Assert.Empty(storage.LoadTasks());
            }
            finally
            {
                DeleteTemporaryDirectory(directory);
            }
        }

        private static string CreateTemporaryDirectory()
        {
            string directory = Path.Combine(
                Path.GetTempPath(),
                "StudentTimeManagementTests",
                Guid.NewGuid().ToString("N"));

            Directory.CreateDirectory(directory);
            return directory;
        }

        private static void DeleteTemporaryDirectory(string directory)
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, true);
        }
    }
}