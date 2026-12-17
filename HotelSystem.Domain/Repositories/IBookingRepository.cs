using HotelSystem.Domain.Models;
using HotelSystem.Domain.Shared.Enums;

namespace HotelSystem.Domain.Repositories;

/// <summary>
/// Порт репозитория бронирований с поддержкой аналитических запросов
/// </summary>
public interface IBookingRepository : IRepository<Booking>
{
    /// <summary>
    /// Возвращает уникальных клиентов, проживавших в номерах указанной категории
    /// </summary>
    public Task<List<Client>> GetClientsByRoomCategoryAsync(RoomCategory roomCategory);

    /// <summary>
    /// Возвращает номера, занятые на указанную дату
    /// </summary>
    public Task<List<Room>> GetCurrentlyBookedRoomsAsync(DateTime currentDate);

    /// <summary>
    /// Возвращает пять наиболее часто бронируемых номеров
    /// </summary>
    public Task<List<RoomBookingCountResult>> GetTop5MostFrequentlyBookedRoomsAsync();

    /// <summary>
    /// Возвращает количество бронирований для каждого номера
    /// </summary>
    public Task<List<RoomBookingCountResult>> GetBookingCountForEachRoomAsync();

    /// <summary>
    /// Возвращает пять клиентов с наибольшей суммарной стоимостью проживания
    /// </summary>
    public Task<List<TopClientByCostResult>> GetTop5ClientsByTotalCostAsync();

    /// <summary>
    /// Возвращает бронирования указанного клиента
    /// </summary>
    public Task<List<Booking>> GetByClientIdAsync(int clientId);

    /// <summary>
    /// Возвращает бронирования указанного номера
    /// </summary>
    public Task<List<Booking>> GetByRoomIdAsync(int roomId);
}
