using System.Text;
using System.Text.Json;
using TrainingRequestAPI.Models;

namespace TrainingRequestAPI.Services;

public class PowerAutomateService
{
    private readonly HttpClient _httpClient;
    private readonly string _webhookUrl;

    public PowerAutomateService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _webhookUrl = config["PowerAutomate:WebhookUrl"] ?? string.Empty;
    }

    public async Task<bool> TriggerFlowAsync(TrainingRequest request, string requestId)
    {
        if (string.IsNullOrEmpty(_webhookUrl))
            return false;

        var payload = new
        {
            requestId,
            name = request.Name,
            email = request.Email,
            course = request.Course,
            level = request.Level,
            createdAt = DateTime.UtcNow.ToString("dd/MM/yyyy HH:mm")
        };

        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(_webhookUrl, content);
        return response.IsSuccessStatusCode;
    }
}
