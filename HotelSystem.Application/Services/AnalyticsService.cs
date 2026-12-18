using HotelSystem.Application.Contracts.Analytics;
using HotelSystem.Application.Contracts.Clients;
using HotelSystem.Application.Contracts.Rooms;
using HotelSystem.Application.Mapping;
using HotelSystem.Domain.Repositories;
using HotelSystem.Domain.Shared.Enums;

namespace HotelSystem.Application.Services;

/// <summary>
/// Сервис для выполнения аналитических запросов по данным гостиницы
/// </summary>
public class AnalyticsService(IBookingRepository bookingRepository) : IAnalyticsService
{
    /// <summary>
    /// 1. Выводит клиентов, проживавших в номерах указанного типа, упорядоченных по ФИО
    /// </summary>
    public async Task<List<ClientResponse>> GetClientsByRoomCategoryAsync(RoomCategory roomCategory)
    {
        var clients = await bookingRepository.GetClientsByRoomCategoryAsync(roomCategory);

        return clients
            .Select(client => client.ToResponse())
            .ToList();
    }

    /// <summary>
    /// 2. Выводит номера, занятые на дату проверки
    /// </summary>
    public async Task<List<RoomResponse>> GetCurrentlyBookedRoomsAsync()
    {
        var rooms = await bookingRepository.GetCurrentlyBookedRoomsAsync(DateTime.Today);

        return rooms
            .Select(room => room.ToResponse())
            .ToList();
    }

    /// <summary>
    /// 3. Выводит топ-5 наиболее часто бронируемых номеров
    /// </summary>
    public async Task<List<TopBookedRoomResponse>> GetTop5MostFrequentlyBookedRoomsAsync()
    {
        var results = await bookingRepository.GetTop5MostFrequentlyBookedRoomsAsync();

        return results
            .Select(result => new TopBookedRoomResponse
            {
                RoomId = result.RoomId,
                RoomNumber = result.RoomNumber,
                BookingCount = result.BookingCount
            })
            .ToList();
    }

    /// <summary>
    /// 4. Выводит количество бронирований для каждого номера
    /// </summary>
    public async Task<List<RoomBookingCountResponse>> GetBookingCountForEachRoomAsync()
    {
        var results = await bookingRepository.GetBookingCountForEachRoomAsync();

        return results
            .Select(result => new RoomBookingCountResponse
            {
                RoomId = result.RoomId,
                RoomNumber = result.RoomNumber,
                BookingCount = result.BookingCount
            })
            .ToList();
    }

    /// <summary>
    /// 5. Выводит топ-5 клиентов по суммарной стоимости проживания
    /// </summary>
    public async Task<List<TopClientByCostResponse>> GetTop5ClientsByTotalCostAsync()
    {
        var results = await bookingRepository.GetTop5ClientsByTotalCostAsync();

        return results
            .Select(result => new TopClientByCostResponse
            {
                LastName = result.LastName,
                FirstName = result.FirstName,
                Patronymic = result.Patronymic,
                TotalCost = result.TotalCost
            })
            .ToList();
    }
}