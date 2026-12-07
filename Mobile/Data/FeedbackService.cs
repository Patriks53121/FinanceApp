using System.Net;
using System.Net.Http.Json;
using Mobile.Models;

namespace Mobile.Data;

public class FeedbackService
{
    private const string BaseUrl = "http://10.0.2.2:5018/";

    private readonly HttpClient _httpClient = new()
    {
        BaseAddress = new Uri(BaseUrl),
        Timeout = TimeSpan.FromSeconds(15)
    };

    public async Task<List<FeedbackModel>> GetFeedbacksAsync(CancellationToken cancellationToken = default)
    {
        var feedbacks = await _httpClient.GetFromJsonAsync<List<FeedbackModel>>(
            "api/feedback", cancellationToken);

        return feedbacks ?? [];
    }

    public async Task<FeedbackModel?> GetFeedbackByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync($"api/feedback/{id}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<FeedbackModel>(cancellationToken);
    }

    public async Task<FeedbackModel?> CreateFeedbackAsync(FeedbackModel feedback, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/feedback", feedback, cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<FeedbackModel>(cancellationToken);
    }
}
