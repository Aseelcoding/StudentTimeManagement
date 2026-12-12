using System;
using StudentTimeManagement.Domain.Entities;
using StudentTimeManagement.Domain.Enums;

namespace StudentTimeManagement.Domain.Interfaces
{
    public interface IPriorityCalculator
    {
        Priority CalculatePriority(TaskItem task, DateTime now);
    }
}
