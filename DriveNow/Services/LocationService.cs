using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DriveNow.Models;

namespace DriveNow.Services;

public class LocationService
{
    private readonly HttpClient _http;

    public LocationService(HttpClient http)
    {
        _http = http;
    }

    public async Task<ApiResult<List<Location>>> GetAllAsync()
    {
        try
        {
            var locations = await _http.GetFromJsonAsync<List<Location>>("api/locations");
            return ApiResult<List<Location>>.Ok(locations ?? new List<Location>());
        }
        catch (Exception ex) when (IsNetworkOrParseError(ex))
        {
            return ApiResult<List<Location>>.Fail("Could not load locations. Please check your connection and try again.");
        }
    }

    public async Task<ApiResult<Location>> GetByIdAsync(int id)
    {
        try
        {
            var response = await _http.GetAsync($"api/locations/{id}");
            if (!response.IsSuccessStatusCode)
            {
                var message = response.StatusCode == HttpStatusCode.NotFound
                    ? "That location could not be found."
                    : $"The server returned an error ({(int)response.StatusCode}).";
                return ApiResult<Location>.Fail(message);
            }

            var location = await response.Content.ReadFromJsonAsync<Location>();
            return location is null
                ? ApiResult<Location>.Fail("Location not found.")
                : ApiResult<Location>.Ok(location);
        }
        catch (Exception ex) when (IsNetworkOrParseError(ex))
        {
            return ApiResult<Location>.Fail("Could not load this location. Please try again.");
        }
    }

    private static bool IsNetworkOrParseError(Exception ex) =>
        ex is HttpRequestException or TaskCanceledException or JsonException;
}