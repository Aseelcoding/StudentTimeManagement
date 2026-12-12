using System;
using StudentTimeManagement.Domain.Entities;
using StudentTimeManagement.Domain.Enums;
using StudentTimeManagement.Domain.Interfaces;

namespace StudentTimeManagement.Application.Services
{
    public sealed class DeadlinePriorityCalculator : IPriorityCalculator
    {
        private static readonly TimeSpan HighPriorityWindow = TimeSpan.FromHours(24);
        private static readonly TimeSpan MediumPriorityWindow = TimeSpan.FromHours(72);

        public Priority CalculatePriority(TaskItem task, DateTime now)
        {
            if (task == null)
                throw new ArgumentNullException("task");

            if (task.Status == TaskStatus.Completed || !task.Deadline.HasValue)
                return Priority.Low;

            TimeSpan remaining = task.Deadline.Value - now;

            if (remaining <= HighPriorityWindow)
                return Priority.High;

            if (remaining <= MediumPriorityWindow)
                return Priority.Medium;

            return Priority.Low;
        }
    }
}
