using TaskTracker.Core.Models;
using TaskTracker.Core.Services;

namespace TaskTracker.Tests;

public class TaskServiceTests
{
    [Theory]
    [InlineData("RELEASE", "Prepare release")]
    [InlineData("documentation", "Update documentation")]
    [InlineData("LOGIN ERROR", "Fix login bug")]
    public void SearchTasks_MatchesTitleOrDescriptionIgnoringCase(string query, string expectedTitle)
    {
        var service = new TaskService(CreateTasks());

        var result = service.SearchTasks(query);

        var task = Assert.Single(result);
        Assert.Equal(expectedTitle, task.Title);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SearchTasks_WhenQueryIsNullOrBlank_ReturnsAllTasks(string? query)
    {
        var service = new TaskService(CreateTasks());

        var result = service.SearchTasks(query);

        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void FilterTasks_ByState_ReturnsOnlyMatchingTasks()
    {
        var service = new TaskService(CreateTasks());

        var result = service.FilterTasks(TaskState.Pending);

        var task = Assert.Single(result);
        Assert.Equal("Update documentation", task.Title);
    }

    [Fact]
    public void FilterTasks_WithoutState_ReturnsAllTasks()
    {
        var service = new TaskService(CreateTasks());

        Assert.Equal(3, service.FilterTasks().Count);
    }

    [Theory]
    [InlineData(TaskSortField.CreatedAt, "Fix login bug", "Update documentation")]
    [InlineData(TaskSortField.DueDate, "Fix login bug", "Prepare release")]
    public void SortTasks_OrdersBySelectedDate(TaskSortField sortField, string firstTitle, string lastTitle)
    {
        var tasks = CreateTasks();
        var service = new TaskService(tasks);

        var result = service.SortTasks(sortField);

        Assert.Equal(firstTitle, result[0].Title);
        Assert.Equal(lastTitle, result[^1].Title);
        Assert.Equal("Prepare release", tasks[0].Title);
    }

    private static TaskItem[] CreateTasks()
    {
        return
        [
            new TaskItem("Prepare release", "Review release notes", TaskState.InProgress,
                new DateTime(2026, 1, 10), new DateTime(2026, 1, 20)),
            new TaskItem("Update documentation", "Document the new search feature", TaskState.Pending,
                new DateTime(2026, 1, 12), new DateTime(2026, 1, 18)),
            new TaskItem("Fix login bug", "Verify login error handling", TaskState.Completed,
                new DateTime(2026, 1, 8), new DateTime(2026, 1, 15))
        ];
    }
}
