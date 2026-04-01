using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using DocuBot.Cli.Models;

namespace DocuBot.Cli.AI;

public class GroqProvider : IAiProvider
{
    private readonly HttpClient _http;
    private readonly string _apiKey;
    private readonly string _model;
    private const string GroqApiUrl = "https://api.groq.com/openai/v1/chat/completions";

    public GroqProvider(HttpClient http, IConfiguration config)
    {
        _http = http;
        _apiKey = config["AiSettings:GroqApiKey"] ?? string.Empty;
        _model = config["AiSettings:GroqModel"] ?? "llama3-8b-8192";
    }

    public async Task<string> GenerateTextAsync(string systemPrompt, string userPrompt)
    {
        var messages = new List<GroqMessage>();

        if (!string.IsNullOrWhiteSpace(systemPrompt))
        {
            messages.Add(new GroqMessage { role = "system", content = systemPrompt });
        }

        messages.Add(new GroqMessage { role = "user", content = userPrompt });

        var request = new GroqRequest
        {
            model = _model,
            messages = messages
        };

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, GroqApiUrl);
        httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        httpRequest.Content = JsonContent.Create(request);

        var response = await _http.SendAsync(httpRequest);

        var rawJson = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception($"Groq API error ({response.StatusCode}): {rawJson}");
        }

        var result = JsonSerializer.Deserialize<GroqResponse>(rawJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        var text = result?.choices?.FirstOrDefault()?.message?.content;

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new Exception($"Groq returned an empty response. Raw response: {rawJson}");
        }

        return text;
    }

    public async Task<ValidationResult> ValidateAsync(string systemPrompt, string userPrompt)
    {
        try
        {
            var responseText = await GenerateTextAsync(systemPrompt, userPrompt);
            return AiParsingUtils.ParseValidationResult(responseText);
        }
        catch (Exception ex)
        {
            return new ValidationResult { IsValid = false, Reason = $"Agent failed to execute: {ex.Message}" };
        }
    }
}
