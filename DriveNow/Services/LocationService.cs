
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

    // Get all locations
    public async Task<ApiResult<List<Location>>> GetAllAsync()
    {
        try
        {
            var locations = await _http.GetFromJsonAsync<List<Location>>("api/locations");

            return ApiResult<List<Location>>.Ok(
                locations ?? new List<Location>());
        }
        catch (Exception ex) when (IsNetworkOrParseError(ex))
        {
            return ApiResult<List<Location>>.Fail(
                "Could not load locations. Please check your connection and try again.");
        }
    }

    // Get one location using its ID
    // Uses the working locations list endpoint instead of requesting api/locations/{id}
    public async Task<ApiResult<Location>> GetByIdAsync(int id)
    {
        try
        {
            var result = await GetAllAsync();

            if (!result.Success || result.Data is null)
            {
                return ApiResult<Location>.Fail(
                    result.ErrorMessage ?? "Could not load locations.");
            }

            var location = result.Data.FirstOrDefault(l => l.Id == id);

            if (location is null)
            {
                return ApiResult<Location>.Fail(
                    "That location could not be found.");
            }

            return ApiResult<Location>.Ok(location);
        }
        catch (Exception ex) when (IsNetworkOrParseError(ex))
        {
            return ApiResult<Location>.Fail(
                "Could not load this location. Please try again.");
        }
    }

    // Check for network or JSON errors
    private static bool IsNetworkOrParseError(Exception ex) =>
        ex is HttpRequestException
        or TaskCanceledException
        or JsonException;
}
