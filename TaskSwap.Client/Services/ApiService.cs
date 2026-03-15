using TaskSwap.Shared.Models;
using System.Net.Http.Json;
using TaskSwap.Shared.DTOs;

namespace TaskSwap.Client.Services;

public class ApiService
{
    private readonly HttpClient _http;

    public ApiService(HttpClient http)
    {
        _http = http;
    }

    // Tasks
    public async Task<List<TaskDto>> GetOpenTasks() =>
        await _http.GetFromJsonAsync<List<TaskDto>>("api/tasks") ?? new();

    public async Task<TaskDetailDto?> GetTask(int id) =>
        await _http.GetFromJsonAsync<TaskDetailDto>($"api/tasks/{id}");

    public async Task<TaskDto?> CreateTask(CreateTaskDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/tasks", dto);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<TaskDto>()
            : null;
    }

    public async Task<object?> BookTask(int id)
    {
        var response = await _http.PostAsync($"api/tasks/{id}/book", null);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<object>()
            : null;
    }

    public async Task<bool> StartSession(int sessionId)
    {
        var response = await _http.PostAsync($"api/tasks/sessions/{sessionId}/start", null);
        return response.IsSuccessStatusCode;
    }

    public async Task<object?> CompleteSession(int sessionId, CompleteSessionDto dto)
    {
        var response = await _http.PostAsJsonAsync($"api/tasks/sessions/{sessionId}/complete", dto);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<object>()
            : null;
    }

    public async Task<List<TaskDto>> GetMyTasks() =>
        await _http.GetFromJsonAsync<List<TaskDto>>("api/tasks/my") ?? new();

    // Profile
    public async Task<ProfileDto?> GetProfile() =>
    await _http.GetFromJsonAsync<ProfileDto>("api/profile");

    public async Task<int?> GetBalance() =>
        await _http.GetFromJsonAsync<int>("api/profile/balance");

    // Reviews
    public async Task<bool> CreateReview(CreateReviewDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/reviews", dto);
        return response.IsSuccessStatusCode;
    }

    public async Task<List<ReviewDto>?> GetUserReviews(int userId) =>
        await _http.GetFromJsonAsync<List<ReviewDto>>($"api/reviews/user/{userId}");
}