
using System.Net.Http.Headers;

namespace RoomyaFE.Services;

public class ApiClient
{
    private readonly HttpClient _http;
    private readonly IHttpContextAccessor _ctx;

    public ApiClient(HttpClient http, IHttpContextAccessor accessor)
    {
        _http = http;
        _ctx = accessor;
    }

    private void AttachToken()
    {
        var token = _ctx.HttpContext?.Session.GetString("jwt");
        if (!string.IsNullOrEmpty(token))
        {
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        else
        {
            _http.DefaultRequestHeaders.Authorization = null;
        }
    }

    public async Task<HttpResponseMessage> GetAsync(string url)
    {
        AttachToken();
        return await _http.GetAsync(url);
    }

    public async Task<HttpResponseMessage> PostAsync<T>(string url, T body)
    {
        AttachToken();
        return await _http.PostAsJsonAsync(url, body);
    }

    public async Task<HttpResponseMessage> PutAsync<T>(string url, T body)
    {
        AttachToken();
        return await _http.PutAsJsonAsync(url, body);
    }

    public async Task<HttpResponseMessage> DeleteAsync(string url)
    {
        AttachToken();
        return await _http.DeleteAsync(url);
    }
}
