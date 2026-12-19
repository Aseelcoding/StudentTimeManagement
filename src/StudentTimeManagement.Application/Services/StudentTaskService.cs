using System;
using System.Collections.Generic;
using StudentTimeManagement.Domain.Entities;
using StudentTimeManagement.Domain.Enums;

namespace StudentTimeManagement.Application.Services
{
    /// <summary>Scopes task operations to the authenticated account's unique username.</summary>
    public sealed class StudentTaskService
    {
        private readonly string _ownerId;
        private readonly TaskManager _tasks;

        public StudentTaskService(string ownerId, TaskManager tasks)
        {
            if (string.IsNullOrWhiteSpace(ownerId))
                throw new ArgumentException("A student ID is required.", "ownerId");
            _tasks = tasks ?? throw new ArgumentNullException("tasks");
            _ownerId = ownerId.Trim();
        }

        public IList<TaskItem> GetAll() { return _tasks.GetTasks(_ownerId); }
        public TaskItem GetById(string taskId) { return _tasks.GetTaskById(_ownerId, taskId); }

        public void Add(TaskItem task, DateTime now)
        {
            EnsureOwner(task);
            _tasks.AddTask(task, now);
        }

        public bool Update(TaskItem task, DateTime now)
        {
            EnsureOwner(task);
            return _tasks.UpdateTask(task, now);
        }

        public bool Delete(string taskId) { return _tasks.DeleteTask(_ownerId, taskId); }

        public bool ChangeStatus(string taskId, TaskStatus status)
        {
            return _tasks.ChangeTaskStatus(_ownerId, taskId, status);
        }

        private void EnsureOwner(TaskItem task)
        {
            if (task == null) throw new ArgumentNullException("task");
            if (!string.Equals(task.OwnerId, _ownerId, StringComparison.Ordinal))
                throw new InvalidOperationException("A student cannot create or modify another student's task.");
        }
    }
}