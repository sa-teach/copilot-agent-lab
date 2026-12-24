namespace TaskTracker.Core.Models;

public enum TaskState
{
    Pending,
    InProgress,
    Completed
}

public sealed class TaskItem
{
    public TaskItem(string title, string description, TaskState state, DateTime createdAt, DateTime? dueDate = null)
    {
        Title = title;
        Description = description;
        State = state;
        CreatedAt = createdAt;
        DueDate = dueDate;
    }

    public string Title { get; }

    public string Description { get; }

    public TaskState State { get; }

    public DateTime CreatedAt { get; }

    public DateTime? DueDate { get; }
}
