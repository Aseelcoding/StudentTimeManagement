using System;

namespace StudentTimeManagement.Domain.Entities
{
    public sealed class Subtask
    {
        public string SubtaskId { get; private set; }
        public string Title { get; private set; }
        public bool IsCompleted { get; private set; }

        public Subtask(string subtaskId, string title, bool isCompleted)
        {
            if (string.IsNullOrWhiteSpace(subtaskId))
                throw new ArgumentException("Subtask ID cannot be empty.", "subtaskId");

            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Subtask title cannot be empty.", "title");

            SubtaskId = subtaskId;
            Title = title.Trim();
            IsCompleted = isCompleted;
        }

        public Subtask(string title)
            : this(Guid.NewGuid().ToString("N"), title, false)
        {
        }

        public void MarkDone()
        {
            IsCompleted = true;
        }

        public void MarkNotDone()
        {
            IsCompleted = false;
        }
    }
}
