using System.Net.Http.Json;
using System.Text.Json;

namespace CulinaCore.Services;

public class GeminiService(HttpClient http, IConfiguration configuration)
{
    public async Task<string> AskAsync(string question, string context, CancellationToken cancellationToken)
    {
        var key = configuration["Gemini:ApiKey"] ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        if (string.IsNullOrWhiteSpace(key)) return "The assistant is not configured yet. Add a Gemini API key in Visual Studio User Secrets or the GEMINI_API_KEY environment variable. The rest of CulinaCore remains available.";
        var model = configuration["Gemini:Model"] ?? "gemini-3.5-flash-lite";
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent";
        var prompt = $"You are CulinaCore's restaurant operations assistant. Use only the factual context provided. Do not invent stock or prices. Give concise practical guidance and state when data is missing. Never claim to perform an action.\n\nRestaurant data:\n{context}\n\nUser question: {question}";
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Add("x-goog-api-key", key);
            request.Content = JsonContent.Create(new { contents = new[] { new { parts = new[] { new { text = prompt } } } } });
            using var response = await http.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode) return $"The assistant service returned {(int)response.StatusCode}. Please try again shortly; operational records are unaffected.";
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
            return json.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString() ?? "I could not generate a response. Please try a more specific question.";
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return "The assistant service is temporarily unavailable or returned an unreadable response. Please try again shortly; restaurant records are unaffected.";
        }
    }
}

