using TaskTracker.Core.Models;

namespace TaskTracker.Core.Services;

public sealed class TaskService
{
    private readonly List<TaskItem> _tasks;

    public TaskService(IEnumerable<TaskItem>? tasks = null)
    {
        _tasks = tasks?.ToList() ?? [];
    }

    public void AddTask(TaskItem task)
    {
        ArgumentNullException.ThrowIfNull(task);
        _tasks.Add(task);
    }

    public IReadOnlyList<TaskItem> GetAllTasks()
    {
        return _tasks.ToList();
    }

    public IReadOnlyList<TaskItem> SearchTasks(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return GetAllTasks();
        }

        return _tasks
            .Where(task => task.Title.Contains(query, StringComparison.OrdinalIgnoreCase)
                || task.Description.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public IReadOnlyList<TaskItem> FilterTasks(TaskState? state = null)
    {
        return _tasks
            .Where(task => state is null || task.State == state)
            .ToList();
    }

    public IReadOnlyList<TaskItem> SortTasks(TaskSortField sortField, bool descending = false)
    {
        IOrderedEnumerable<TaskItem> sortedTasks = sortField switch
        {
            TaskSortField.CreatedAt => descending
                ? _tasks.OrderByDescending(task => task.CreatedAt)
                : _tasks.OrderBy(task => task.CreatedAt),
            TaskSortField.DueDate => descending
                ? _tasks.OrderByDescending(task => task.DueDate)
                : _tasks.OrderBy(task => task.DueDate),
            _ => throw new ArgumentOutOfRangeException(nameof(sortField), sortField, "Unsupported task sort field.")
        };

        return sortedTasks.ToList();
    }
}
