namespace DriveNow.Services;

public class AppState
{
    private readonly CarService _carService;
    private readonly BookingService _bookingService;

    public AppState(CarService carService, BookingService bookingService)
    {
        _carService = carService;
        _bookingService = bookingService;
    }

    public int? AvailableCars { get; private set; }
    public int? ActiveBookings { get; private set; }

    // Components subscribe to this to find out when the numbers change
    public event Action? OnChange;

    public async Task RefreshAsync()
    {
        var carsTask = _carService.GetAllAsync();
        var bookingsTask = _bookingService.GetAllAsync();
        await Task.WhenAll(carsTask, bookingsTask);

        var cars = await carsTask;
        var bookings = await bookingsTask;

        AvailableCars = cars.Success ? cars.Data!.Count(c => c.Available) : null;
        ActiveBookings = bookings.Success
            ? bookings.Data!.Count(b => b.EndDate.Date >= DateTime.Today)
            : null;

        OnChange?.Invoke();
    }
}