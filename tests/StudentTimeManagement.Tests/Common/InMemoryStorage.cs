using System.Collections.Generic;
using StudentTimeManagement.Application.Interfaces;
using StudentTimeManagement.Domain.Entities;

namespace StudentTimeManagement.Tests.Common
{
    public sealed class InMemoryStorage : IStorage
    {
        private readonly List<TaskItem> _tasks;

        public InMemoryStorage()
        {
            _tasks = new List<TaskItem>();
        }

        public InMemoryStorage(IEnumerable<TaskItem> tasks)
        {
            _tasks = tasks == null
                ? new List<TaskItem>()
                : new List<TaskItem>(tasks);
        }

        public IList<TaskItem> LoadTasks()
        {
            return new List<TaskItem>(_tasks);
        }

        public void SaveTasks(IList<TaskItem> tasks)
        {
            _tasks.Clear();

            if (tasks != null)
                _tasks.AddRange(tasks);
        }
    }
}
