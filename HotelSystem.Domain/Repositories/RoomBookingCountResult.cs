namespace HotelSystem.Domain.Repositories;

/// <summary>
/// Результат подсчёта бронирований по номеру
/// </summary>
public record RoomBookingCountResult(
    int RoomId,
    int RoomNumber,
    int BookingCount);