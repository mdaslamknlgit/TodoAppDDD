namespace Todo.Domain.Entities
{
    public class TodoItem
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? CompletedAt { get; private set; }
        public bool IsCompleted => CompletedAt.HasValue;

        // Constructor for creating new Todo items
        public TodoItem(string title, string description)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty.");

            Id = Guid.NewGuid();
            Title = title;
            Description = description;
            CreatedAt = DateTime.UtcNow;
        }

        // Mark as completed
        public void MarkCompleted()
        {
            if (IsCompleted)
                throw new InvalidOperationException("Task is already completed.");

            CompletedAt = DateTime.UtcNow;
        }

        // Update title and description
        public void Update(string title, string description)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty.");

            Title = title;
            Description = description;
        }
    }
}
