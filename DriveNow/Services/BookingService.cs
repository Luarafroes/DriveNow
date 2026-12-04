using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DriveNow.Models;

namespace DriveNow.Services;

public class BookingService
{
    private readonly HttpClient _http;

    public BookingService(HttpClient http)
    {
        _http = http;
    }

    public async Task<ApiResult<List<Booking>>> GetAllAsync()
    {
        try
        {
            var bookings = await _http.GetFromJsonAsync<List<Booking>>("api/bookings");
            return ApiResult<List<Booking>>.Ok(bookings ?? new List<Booking>());
        }
        catch (Exception ex) when (IsNetworkOrParseError(ex))
        {
            return ApiResult<List<Booking>>.Fail("Could not load bookings. Please check your connection and try again.");
        }
    }

    public async Task<ApiResult<Booking>> GetByIdAsync(int id)
    {
        try
        {
            var response = await _http.GetAsync($"api/bookings/{id}");
            if (!response.IsSuccessStatusCode)
                return ApiResult<Booking>.Fail(MessageFor(response));

            var booking = await response.Content.ReadFromJsonAsync<Booking>();
            return booking is null
                ? ApiResult<Booking>.Fail("Booking not found.")
                : ApiResult<Booking>.Ok(booking);
        }
        catch (Exception ex) when (IsNetworkOrParseError(ex))
        {
            return ApiResult<Booking>.Fail("Could not load this booking. Please try again.");
        }
    }

    public async Task<ApiResult<Booking>> CreateAsync(Booking booking)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/bookings", booking);
            if (!response.IsSuccessStatusCode)
                return ApiResult<Booking>.Fail(MessageFor(response));

            var created = await response.Content.ReadFromJsonAsync<Booking>();
            return ApiResult<Booking>.Ok(created ?? booking);
        }
        catch (Exception ex) when (IsNetworkOrParseError(ex))
        {
            return ApiResult<Booking>.Fail("Could not create the booking. Please try again.");
        }
    }

    public async Task<ApiResult> DeleteAsync(int id)
    {
        try
        {
            var response = await _http.DeleteAsync($"api/bookings/{id}");
            return response.IsSuccessStatusCode
                ? ApiResult.Ok()
                : ApiResult.Fail(MessageFor(response));
        }
        catch (Exception ex) when (IsNetworkOrParseError(ex))
        {
            return ApiResult.Fail("Could not delete the booking. Please try again.");
        }
    }

    private static string MessageFor(HttpResponseMessage response)
    {
        return response.StatusCode switch
        {
            HttpStatusCode.Conflict => "This car is already booked for those dates. Please choose different dates or another car.",
            HttpStatusCode.BadRequest => "The booking details were rejected. Please check the car, dates and customer name.",
            HttpStatusCode.NotFound => "That booking or car could not be found.",
            _ => $"The server returned an error ({(int)response.StatusCode})."
        };
    }

    private static bool IsNetworkOrParseError(Exception ex) =>
        ex is HttpRequestException or TaskCanceledException or JsonException;
}