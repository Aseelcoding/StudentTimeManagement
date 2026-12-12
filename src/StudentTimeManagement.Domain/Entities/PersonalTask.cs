using System;
using StudentTimeManagement.Domain.Enums;

namespace StudentTimeManagement.Domain.Entities
{
    public sealed class PersonalTask : TaskItem
    {
        public string ActivityType { get; private set; }
        public bool IsRecurring { get; private set; }

        public override Category Category
        {
            get { return Category.Personal; }
        }

        public override TimeSpan ReminderLeadTime
        {
            get { return TimeSpan.FromHours(1); }
        }

        public PersonalTask(
            string taskId,
            string ownerId,
            string title,
            string description,
            DateTime? deadline,
            Priority manualPriority,
            string activityType,
            bool isRecurring)
            : base(taskId, ownerId, title, description, deadline, manualPriority)
        {
            if (string.IsNullOrWhiteSpace(activityType))
                throw new ArgumentException("Activity type cannot be empty.", "activityType");

            ActivityType = activityType.Trim();
            IsRecurring = isRecurring;
        }

        public override string GetDetails()
        {
            return "Activity: " + ActivityType
                + " | Recurring: " + (IsRecurring ? "Yes" : "No");
        }
    }
}
