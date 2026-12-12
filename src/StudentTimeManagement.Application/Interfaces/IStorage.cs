using System.Collections.Generic;
using StudentTimeManagement.Domain.Entities;

namespace StudentTimeManagement.Application.Interfaces
{
    /// <summary>
    /// Defines persistence operations required by application services.
    /// The Infrastructure layer provides the concrete JSON implementation.
    /// </summary>
    public interface IStorage
    {
        IList<TaskItem> LoadTasks();

        void SaveTasks(IList<TaskItem> tasks);
    }
}
