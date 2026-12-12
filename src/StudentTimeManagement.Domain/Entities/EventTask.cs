using System;
using StudentTimeManagement.Domain.Enums;

namespace StudentTimeManagement.Domain.Entities
{
    public sealed class EventTask : TaskItem
    {
        public string Venue { get; private set; }
        public DateTime StartTime { get; private set; }
        public DateTime EndTime { get; private set; }

        public override Category Category
        {
            get { return Category.Event; }
        }

        public override TimeSpan ReminderLeadTime
        {
            get { return TimeSpan.FromHours(2); }
        }

        public EventTask(
            string taskId,
            string ownerId,
            string title,
            string description,
            DateTime? deadline,
            Priority manualPriority,
            string venue,
            DateTime startTime,
            DateTime endTime)
            : base(taskId, ownerId, title, description, deadline, manualPriority)
        {
            if (string.IsNullOrWhiteSpace(venue))
                throw new ArgumentException("Venue cannot be empty.", "venue");

            if (endTime <= startTime)
                throw new ArgumentException("Event end time must be later than start time.");

            Venue = venue.Trim();
            StartTime = startTime;
            EndTime = endTime;
        }

        public override string GetDetails()
        {
            return "Venue: " + Venue
                + " | Event: " + StartTime.ToString("g")
                + " - " + EndTime.ToString("g");
        }
    }
}
