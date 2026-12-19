using System;
using System.Collections.Generic;
using System.Linq;
using StudentTimeManagement.Application.Interfaces;
using StudentTimeManagement.Domain.Entities;
using StudentTimeManagement.Domain.Enums;
using StudentTimeManagement.Domain.Interfaces;

namespace StudentTimeManagement.Application.Services
{
    public sealed class TaskManager
    {
        private readonly IStorage _storage;
        private readonly IPriorityCalculator _priorityCalculator;
        private readonly List<TaskItem> _tasks;

        public TaskManager(IStorage storage, IPriorityCalculator priorityCalculator)
        {
            if (storage == null)
                throw new ArgumentNullException("storage");

            if (priorityCalculator == null)
                throw new ArgumentNullException("priorityCalculator");

            _storage = storage;
            _priorityCalculator = priorityCalculator;
            IList<TaskItem> loadedTasks = storage.LoadTasks();
            _tasks = loadedTasks == null
                ? new List<TaskItem>()
                : new List<TaskItem>(loadedTasks);
        }

        public IList<TaskItem> GetTasks(string ownerId)
        {
            ValidateOwnerId(ownerId);
            Reload();

            return _tasks
                .Where(task => task.OwnerId == ownerId)
                .OrderBy(task => task.Deadline.HasValue ? task.Deadline.Value : DateTime.MaxValue)
                .ToList();
        }

        public TaskItem GetTaskById(string ownerId, string taskId)
        {
            ValidateOwnerId(ownerId);
            Reload();

            if (string.IsNullOrWhiteSpace(taskId))
                throw new ArgumentException("Task ID cannot be empty.", "taskId");

            return _tasks.FirstOrDefault(
                task => task.OwnerId == ownerId && task.TaskId == taskId);
        }

        public void AddTask(TaskItem task, DateTime now)
        {
            Reload();

            if (task == null)
                throw new ArgumentNullException("task");

            if (_tasks.Any(existing => existing.TaskId == task.TaskId))
                throw new InvalidOperationException("A task with the same ID already exists.");

            task.UpdateCalculatedPriority(_priorityCalculator, now);
            _tasks.Add(task);
            Save();
        }

        public bool UpdateTask(TaskItem task, DateTime now)
        {
            Reload();

            if (task == null)
                throw new ArgumentNullException("task");

            int index = _tasks.FindIndex(existing => existing.TaskId == task.TaskId);
            if (index < 0 || _tasks[index].OwnerId != task.OwnerId)
                return false;

            task.UpdateCalculatedPriority(_priorityCalculator, now);
            _tasks[index] = task;
            Save();
            return true;
        }

        public bool DeleteTask(string ownerId, string taskId)
        {
            ValidateOwnerId(ownerId);

            TaskItem existing = GetTaskById(ownerId, taskId);
            if (existing == null)
                return false;

            _tasks.Remove(existing);
            Save();
            return true;
        }

        public bool ChangeTaskStatus(
            string ownerId,
            string taskId,
            TaskStatus status)
        {
            TaskItem task = GetTaskById(ownerId, taskId);
            if (task == null)
                return false;

            task.ChangeStatus(status);
            Save();
            return true;
        }

        public void RefreshCalculatedPriorities(DateTime now)
        {
            Reload();

            foreach (TaskItem task in _tasks)
                task.UpdateCalculatedPriority(_priorityCalculator, now);

            Save();
        }

        private void Reload()
        {
            IList<TaskItem> loadedTasks = _storage.LoadTasks();
            _tasks.Clear();

            if (loadedTasks != null)
                _tasks.AddRange(loadedTasks);

            foreach (TaskItem task in _tasks)
                task.UpdateCalculatedPriority(_priorityCalculator, DateTime.Now);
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
