using System;
using StudentTimeManagement.Domain.Enums;

namespace StudentTimeManagement.Domain.Entities
{
    public sealed class WorkTask : TaskItem
    {
        public string Workplace { get; private set; }
        public TimeSpan ShiftStart { get; private set; }
        public TimeSpan ShiftEnd { get; private set; }

        public override Category Category
        {
            get { return Category.Work; }
        }

        public override TimeSpan ReminderLeadTime
        {
            get { return TimeSpan.FromHours(3); }
        }

        public WorkTask(
            string taskId,
            string ownerId,
            string title,
            string description,
            DateTime? deadline,
            Priority manualPriority,
            string workplace,
            TimeSpan shiftStart,
            TimeSpan shiftEnd)
            : base(taskId, ownerId, title, description, deadline, manualPriority)
        {
            if (string.IsNullOrWhiteSpace(workplace))
                throw new ArgumentException("Workplace cannot be empty.", "workplace");

            if (shiftStart < TimeSpan.Zero || shiftStart >= TimeSpan.FromDays(1))
                throw new ArgumentOutOfRangeException("shiftStart");

            if (shiftEnd < TimeSpan.Zero || shiftEnd >= TimeSpan.FromDays(1))
                throw new ArgumentOutOfRangeException("shiftEnd");

            if (shiftStart == shiftEnd)
                throw new ArgumentException("Shift start and end cannot be the same.");

            Workplace = workplace.Trim();
            ShiftStart = shiftStart;
            ShiftEnd = shiftEnd;
        }

        public override string GetDetails()
        {
            return "Workplace: " + Workplace
                + " | Shift: " + ShiftStart.ToString(@"hh\:mm")
                + " - " + ShiftEnd.ToString(@"hh\:mm");
        }
    }
}
