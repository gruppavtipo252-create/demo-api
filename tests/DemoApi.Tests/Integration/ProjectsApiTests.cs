using System.Net;
using System.Net.Http.Json;
using DemoApi.Domain;
using Microsoft.AspNetCore.Mvc.Testing;

namespace DemoApi.Tests.Integration;

[Collection(ApiCollection.Name)]
public class ProjectsApiTests(WebApplicationFactory<Program> factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Create_ReturnsCreatedWithLocation()
    {
        var response = await _client.PostAsJsonAsync("/api/projects", new { name = TestApi.Unique("project") });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
    }

    [Fact]
    public async Task Create_DuplicateName_ReturnsConflict()
    {
        var name = TestApi.Unique("duplicate");
        (await _client.PostAsJsonAsync("/api/projects", new { name })).EnsureSuccessStatusCode();

        var response = await _client.PostAsJsonAsync("/api/projects", new { name });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Create_EmptyName_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync("/api/projects", new { name = "" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_Unknown_ReturnsNotFound()
    {
        var response = await _client.GetAsync($"/api/projects/{int.MaxValue}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetStats_SummarizesOnlyProjectTasks_AndExcludesCompletedFromOverdue()
    {
        var project = await _client.CreateProjectAsync();
        var empty = await _client.GetFromJsonAsync<ProjectStats>($"/api/projects/{project.Id}/stats", TestApi.Json);
        Assert.Equal(new ProjectStats(project.Id, 0, 0, 0, 0, 0), empty);

        await _client.CreateTaskAsync(project.Id, "Ещё не начата");
        var inProgress = await _client.CreateTaskAsync(project.Id, "В работе");
        (await _client.ChangeStatusAsync(inProgress.Id, TaskItemStatus.InProgress)).EnsureSuccessStatusCode();
        var overdueResponse = await _client.PostAsJsonAsync("/api/tasks", new
        {
            projectId = project.Id,
            title = "Просрочена",
            dueDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-2)),
        });
        overdueResponse.EnsureSuccessStatusCode();
        var overdue = (await overdueResponse.Content.ReadFromJsonAsync<TaskItem>(TestApi.Json))!;
        await _client.CreateTaskAsync((await _client.CreateProjectAsync()).Id, "Задача другого проекта");

        var stats = await _client.GetFromJsonAsync<ProjectStats>($"/api/projects/{project.Id}/stats", TestApi.Json);

        Assert.Equal(new ProjectStats(project.Id, 3, 2, 1, 0, 1), stats);

        (await _client.ChangeStatusAsync(overdue.Id, TaskItemStatus.InProgress)).EnsureSuccessStatusCode();
        (await _client.ChangeStatusAsync(overdue.Id, TaskItemStatus.Done)).EnsureSuccessStatusCode();
        var afterCompletion = await _client.GetFromJsonAsync<ProjectStats>($"/api/projects/{project.Id}/stats", TestApi.Json);
        Assert.Equal(new ProjectStats(project.Id, 3, 1, 1, 1, 0), afterCompletion);
    }

    [Fact]
    public async Task GetStats_UnknownProject_ReturnsNotFound()
    {
        var response = await _client.GetAsync($"/api/projects/{int.MaxValue}/stats");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
