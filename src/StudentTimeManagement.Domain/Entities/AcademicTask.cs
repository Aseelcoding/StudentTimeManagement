using System;
using StudentTimeManagement.Domain.Enums;

namespace StudentTimeManagement.Domain.Entities
{
    public sealed class AcademicTask : TaskItem
    {
        public string CourseName { get; private set; }

        public override Category Category
        {
            get { return Category.Academic; }
        }

        public AcademicTask(
            string taskId,
            string ownerId,
            string title,
            string description,
            DateTime? deadline,
            Priority manualPriority,
            string courseName)
            : base(taskId, ownerId, title, description, deadline, manualPriority)
        {
            if (string.IsNullOrWhiteSpace(courseName))
                throw new ArgumentException("Course name cannot be empty.", "courseName");

            CourseName = courseName.Trim();
        }

        public override string GetDetails()
        {
            return "Course: " + CourseName;
        }
    }
}
