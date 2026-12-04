using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DriveNow.Models;

namespace DriveNow.Services;

public class CarService
{
    private readonly HttpClient _http;

    // HttpClient is "injected" by .NET (we register it in Program.cs)
    public CarService(HttpClient http)
    {
        _http = http;
    }

    public async Task<ApiResult<List<Car>>> GetAllAsync()
    {
        try
        {
            var cars = await _http.GetFromJsonAsync<List<Car>>("api/cars");
            return ApiResult<List<Car>>.Ok(cars ?? new List<Car>());
        }
        catch (Exception ex) when (IsNetworkOrParseError(ex))
        {
            return ApiResult<List<Car>>.Fail("Could not load cars. Please check your connection and try again.");
        }
    }

    public async Task<ApiResult<Car>> GetByIdAsync(int id)
    {
        try
        {
            var response = await _http.GetAsync($"api/cars/{id}");
            if (!response.IsSuccessStatusCode)
                return ApiResult<Car>.Fail(MessageFor(response, "Could not load this car."));

            var car = await response.Content.ReadFromJsonAsync<Car>();
            return car is null
                ? ApiResult<Car>.Fail("Car not found.")
                : ApiResult<Car>.Ok(car);
        }
        catch (Exception ex) when (IsNetworkOrParseError(ex))
        {
            return ApiResult<Car>.Fail("Could not load this car. Please try again.");
        }
    }

    public async Task<ApiResult<Car>> CreateAsync(Car car)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/cars", car);
            if (!response.IsSuccessStatusCode)
                return ApiResult<Car>.Fail(MessageFor(response, "That registration number is already in use."));

            var created = await response.Content.ReadFromJsonAsync<Car>();
            return ApiResult<Car>.Ok(created ?? car);
        }
        catch (Exception ex) when (IsNetworkOrParseError(ex))
        {
            return ApiResult<Car>.Fail("Could not add the car. Please try again.");
        }
    }

    public async Task<ApiResult> UpdateAsync(Car car)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"api/cars/{car.Id}", car);
            return response.IsSuccessStatusCode
                ? ApiResult.Ok()
                : ApiResult.Fail(MessageFor(response, "That registration number is already in use."));
        }
        catch (Exception ex) when (IsNetworkOrParseError(ex))
        {
            return ApiResult.Fail("Could not update the car. Please try again.");
        }
    }

    public async Task<ApiResult> DeleteAsync(int id)
    {
        try
        {
            var response = await _http.DeleteAsync($"api/cars/{id}");
            return response.IsSuccessStatusCode
                ? ApiResult.Ok()
                : ApiResult.Fail(MessageFor(response, "This car has active bookings and cannot be deleted."));
        }
        catch (Exception ex) when (IsNetworkOrParseError(ex))
        {
            return ApiResult.Fail("Could not delete the car. Please try again.");
        }
    }

    // Turns an HTTP status code into a message a staff member can understand
    private static string MessageFor(HttpResponseMessage response, string conflictMessage)
    {
        return response.StatusCode switch
        {
            HttpStatusCode.Conflict => conflictMessage,
            HttpStatusCode.BadRequest => "The server rejected the data. Please check the details and try again.",
            HttpStatusCode.NotFound => "That record could not be found.",
            _ => $"The server returned an error ({(int)response.StatusCode})."
        };
    }

    private static bool IsNetworkOrParseError(Exception ex) =>
        ex is HttpRequestException or TaskCanceledException or JsonException;
}