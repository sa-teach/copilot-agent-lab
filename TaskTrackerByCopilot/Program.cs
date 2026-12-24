using TaskTracker.Core.Models;
using TaskTracker.Core.Services;

var tasks = new[]
{
    new TaskItem("Prepare release", "Review release notes", TaskState.InProgress,
        new DateTime(2026, 1, 10), new DateTime(2026, 1, 20)),
    new TaskItem("Update documentation", "Document the new search feature", TaskState.Pending,
        new DateTime(2026, 1, 12), new DateTime(2026, 1, 18)),
    new TaskItem("Fix login bug", "Verify login error handling", TaskState.Completed,
        new DateTime(2026, 1, 8), new DateTime(2026, 1, 15))
};

var taskService = new TaskService(tasks);

Console.WriteLine("Search results for 'release':");
foreach (var task in taskService.SearchTasks("release"))
{
    Console.WriteLine($"- {task.Title} ({task.State})");
}

Console.WriteLine("\nPending tasks:");
foreach (var task in taskService.FilterTasks(TaskState.Pending))
{
    Console.WriteLine($"- {task.Title}");
}

Console.WriteLine("\nTasks sorted by due date:");
foreach (var task in taskService.SortTasks(TaskSortField.DueDate))
{
    Console.WriteLine($"- {task.Title}: {task.DueDate:yyyy-MM-dd}");
}
