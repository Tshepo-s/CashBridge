
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace CashBridge.Web.Services;

public sealed class CashBridgeApiClient(
    HttpClient http,
    IHttpContextAccessor context)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private HttpRequestMessage Make(HttpMethod method, string path)
    {
        var request = new HttpRequestMessage(method, path);

        var token = context.HttpContext?.Session.GetString("IdToken");

        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        return request;
    }

    public async Task<T> Get<T>(string path)
    {
        using var request = Make(HttpMethod.Get, path);
        using var response = await http.SendAsync(request);

        return await Read<T>(response);
    }

    public async Task<T> Post<T>(string path, object body)
    {
        using var request = Make(HttpMethod.Post, path);
        request.Content = JsonContent.Create(body);

        using var response = await http.SendAsync(request);

        return await Read<T>(response);
    }

    private static async Task<T> Read<T>(HttpResponseMessage response)
    {
        var responseBody = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            var message = responseBody;

            try
            {
                var error = JsonSerializer.Deserialize<ApiError>(
                    responseBody,
                    JsonOptions);

                if (!string.IsNullOrWhiteSpace(error?.Message))
                {
                    message = error.Message;
                }
            }
            catch (JsonException)
            {
                // Preserve plain-text API errors for troubleshooting.
            }

            throw new InvalidOperationException(
                $"API request failed ({(int)response.StatusCode} " +
                $"{response.ReasonPhrase}). {message}");
        }

        if (string.IsNullOrWhiteSpace(responseBody))
        {
            throw new InvalidOperationException(
                "API returned an empty response.");
        }

        try
        {
            return JsonSerializer.Deserialize<T>(
                responseBody,
                JsonOptions)
                ?? throw new InvalidOperationException(
                    "API returned an empty JSON result.");
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException(
                $"API returned invalid JSON. Response: {responseBody}",
                ex);
        }
    }

    private sealed record ApiError(string? Message);
}
