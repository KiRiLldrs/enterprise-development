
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
        await context.Rooms
            .Where(room => context.Bookings.Any(booking =>
                booking.Room.Id == room.Id &&
                booking.CheckInDate <= currentDate &&
                booking.CheckInDate.AddDays(booking.NumberOfDays) > currentDate))
            .Include(room => room.RoomType)
            .OrderBy(room => room.RoomNumber)
            .ToListAsync();

    /// <inheritdoc />
    public async Task<List<RoomBookingCountResult>> GetTop5MostFrequentlyBookedRoomsAsync()
    {
        var bookingCounts = context.Bookings
            .GroupBy(booking => EF.Property<int>(booking, "RoomId"))
            .Select(group => new
            {
                RoomId = group.Key,
                BookingCount = group.Count()
            });

        return await (
            from bookingCount in bookingCounts
            join room in context.Rooms
                on bookingCount.RoomId equals room.Id
            orderby bookingCount.BookingCount descending, room.RoomNumber
            select new RoomBookingCountResult(
                room.Id,
                room.RoomNumber,
                bookingCount.BookingCount)
        )
        .Take(5)
        .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<List<RoomBookingCountResult>> GetBookingCountForEachRoomAsync()
    {
        var bookingCounts = context.Bookings
            .GroupBy(booking => EF.Property<int>(booking, "RoomId"))
            .Select(group => new
            {
                RoomId = group.Key,
                BookingCount = group.Count()
            });

        return await (
            from bookingCount in bookingCounts
            join room in context.Rooms
                on bookingCount.RoomId equals room.Id
            orderby room.RoomNumber
            select new RoomBookingCountResult(
                room.Id,
                room.RoomNumber,
                bookingCount.BookingCount)
        )
        .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<List<TopClientByCostResult>> GetTop5ClientsByTotalCostAsync()
    {
        var results = await (
            from booking in context.Bookings
            join client in context.Clients
                on EF.Property<int>(booking, "ClientId") equals client.Id
            join room in context.Rooms
                on EF.Property<int>(booking, "RoomId") equals room.Id
            join roomType in context.RoomTypes
                on EF.Property<int>(room, "RoomTypeId") equals roomType.Id
            group new
            {
                booking.NumberOfDays,
                roomType.PricePerDay
            }
            by new
            {
                client.Id,
                client.LastName,
                client.FirstName,
                client.Patronymic
            }
            into clientBookings
            select new
            {
                clientBookings.Key.LastName,
                clientBookings.Key.FirstName,
                clientBookings.Key.Patronymic,
                TotalCost = clientBookings.Sum(booking =>
                    booking.PricePerDay * booking.NumberOfDays)
            }
        )
        .OrderByDescending(result => result.TotalCost)
        .Take(5)
        .ToListAsync();

        return results
            .Select(result => new TopClientByCostResult(
                result.LastName,
                result.FirstName,
                result.Patronymic,
                result.TotalCost))
            .ToList();
    }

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