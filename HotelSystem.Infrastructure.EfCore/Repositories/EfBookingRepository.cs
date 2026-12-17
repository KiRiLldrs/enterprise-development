using HotelSystem.Domain.Models;
using HotelSystem.Domain.Repositories;
using HotelSystem.Domain.Shared.Enums;
using HotelSystem.Infrastructure.EfCore.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelSystem.Infrastructure.EfCore.Repositories;

/// <summary>
/// Репозиторий бронирований гостиницы с хранением данных в базе PostgreSQL
/// </summary>
public class EfBookingRepository(HotelDbContext context) : IBookingRepository
{
    /// <inheritdoc />
    public async Task<List<Booking>> GetAllAsync() =>
        await context.Bookings
            .Include(booking => booking.Client)
            .Include(booking => booking.Room)
                .ThenInclude(room => room.RoomType)
            .ToListAsync();

    /// <inheritdoc />
    public async Task<Booking?> GetByIdAsync(int id) =>
        await context.Bookings
            .Include(booking => booking.Client)
            .Include(booking => booking.Room)
                .ThenInclude(room => room.RoomType)
            .FirstOrDefaultAsync(booking => booking.Id == id);

    /// <inheritdoc />
    public async Task<Booking> AddAsync(Booking booking)
    {
        await context.Bookings.AddAsync(booking);
        await context.SaveChangesAsync();

        return booking;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(int id, Booking booking)
    {
        var affectedRows = await context.Bookings
            .Where(existingBooking => existingBooking.Id == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(
                    existingBooking => EF.Property<int>(existingBooking, "ClientId"),
                    booking.Client.Id)
                .SetProperty(
                    existingBooking => EF.Property<int>(existingBooking, "RoomId"),
                    booking.Room.Id)
                .SetProperty(
                    existingBooking => existingBooking.CheckInDate,
                    booking.CheckInDate)
                .SetProperty(
                    existingBooking => existingBooking.NumberOfDays,
                    booking.NumberOfDays));

        return affectedRows > 0;
    }


    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id)
    {
        var booking = await GetByIdAsync(id);

        if (booking is null)
        {
            return false;
        }

        context.Bookings.Remove(booking);
        await context.SaveChangesAsync();

        return true;
    }

    /// <inheritdoc />
    public async Task<List<Client>> GetClientsByRoomCategoryAsync(RoomCategory roomCategory) =>
        await context.Bookings
            .Where(booking => booking.Room.RoomType.Category == roomCategory)
            .Select(booking => booking.Client)
            .Distinct()
            .OrderBy(client => client.LastName)
            .ThenBy(client => client.FirstName)
            .ThenBy(client => client.Patronymic)
            .ToListAsync();

    /// <inheritdoc />
    public async Task<List<Room>> GetCurrentlyBookedRoomsAsync(DateTime currentDate) =>
        await context.Bookings
            .Where(booking =>
                booking.CheckInDate <= currentDate &&
                booking.CheckInDate.AddDays(booking.NumberOfDays) > currentDate)
            .Select(booking => booking.Room)
            .Distinct()
            .OrderBy(room => room.RoomNumber)
            .ToListAsync();

    /// <inheritdoc />
    public async Task<List<RoomBookingCountResult>> GetTop5MostFrequentlyBookedRoomsAsync() =>
        await context.Bookings
            .GroupBy(booking => booking.Room.RoomNumber)
            .Select(group => new RoomBookingCountResult(
                group.Key,
                group.Count()))
            .OrderByDescending(result => result.BookingCount)
            .ThenBy(result => result.RoomNumber)
            .Take(5)
            .ToListAsync();

    /// <inheritdoc />
    public async Task<List<RoomBookingCountResult>> GetBookingCountForEachRoomAsync() =>
        await context.Bookings
            .GroupBy(booking => booking.Room.RoomNumber)
            .Select(group => new RoomBookingCountResult(
                group.Key,
                group.Count()))
            .OrderBy(result => result.RoomNumber)
            .ToListAsync();

    /// <inheritdoc />
    public async Task<List<TopClientByCostResult>> GetTop5ClientsByTotalCostAsync() =>
        await context.Bookings
            .GroupBy(booking => new
            {
                booking.Client.Id,
                booking.Client.LastName,
                booking.Client.FirstName,
                booking.Client.Patronymic
            })
            .Select(group => new TopClientByCostResult(
                group.Key.LastName,
                group.Key.FirstName,
                group.Key.Patronymic,
                group.Sum(booking =>
                    booking.Room.RoomType.PricePerDay * booking.NumberOfDays)))
            .OrderByDescending(result => result.TotalCost)
            .Take(5)
            .ToListAsync();

    /// <inheritdoc />
    public async Task<List<Booking>> GetByClientIdAsync(int clientId) =>
        await context.Bookings
            .Where(booking => booking.Client.Id == clientId)
            .Include(booking => booking.Client)
            .Include(booking => booking.Room)
                .ThenInclude(room => room.RoomType)
            .ToListAsync();

    /// <inheritdoc />
    public async Task<List<Booking>> GetByRoomIdAsync(int roomId) =>
        await context.Bookings
            .Where(booking => booking.Room.Id == roomId)
            .Include(booking => booking.Client)
            .Include(booking => booking.Room)
                .ThenInclude(room => room.RoomType)
            .ToListAsync();
}
