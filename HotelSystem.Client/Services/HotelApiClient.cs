using System.Net.Http.Json;
using HotelSystem.Application.Contracts.Bookings;
using HotelSystem.Application.Contracts.Clients;
using HotelSystem.Application.Contracts.Rooms;
using HotelSystem.Application.Contracts.RoomTypes;
using HotelSystem.Application.Contracts.Analytics;
using HotelSystem.Domain.Shared.Enums;

namespace HotelSystem.Client.Services;

/// <summary>
/// Клиент для взаимодействия с API гостиничной системы
/// </summary>
public class HotelApiClient(HttpClient httpClient)
{
    /// <summary>
    /// Получает список всех клиентов
    /// </summary>
    public async Task<List<ClientResponse>> GetClientsAsync()
    {
        return await httpClient.GetFromJsonAsync<List<ClientResponse>>("api/Clients")
            ?? [];
    }

    /// <summary>
    /// Получает клиента по идентификатору
    /// </summary>
    public async Task<ClientResponse?> GetClientAsync(int id)
    {
        return await httpClient.GetFromJsonAsync<ClientResponse>($"api/Clients/{id}");
    }

    /// <summary>
    /// Создает нового клиента
    /// </summary>
    public async Task<ClientResponse?> CreateClientAsync(ClientRequest request)
    {
        var response = await httpClient.PostAsJsonAsync("api/Clients", request);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<ClientResponse>();
    }

    /// <summary>
    /// Обновляет данные клиента
    /// </summary>
    public async Task UpdateClientAsync(int id, ClientRequest request)
    {
        var response = await httpClient.PutAsJsonAsync($"api/Clients/{id}", request);

        response.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Удаляет клиента по идентификатору
    /// </summary>
    public async Task DeleteClientAsync(int id)
    {
        var response = await httpClient.DeleteAsync($"api/Clients/{id}");

        response.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Получает список всех комнат
    /// </summary>
    public async Task<List<RoomResponse>> GetRoomsAsync()
    {
        return await httpClient.GetFromJsonAsync<List<RoomResponse>>("api/Rooms")
            ?? [];
    }

    /// <summary>
    /// Получает комнату по идентификатору
    /// </summary>
    public async Task<RoomResponse?> GetRoomAsync(int id)
    {
        return await httpClient.GetFromJsonAsync<RoomResponse>($"api/Rooms/{id}");
    }

    /// <summary>
    /// Создает новую комнату
    /// </summary>
    public async Task<RoomResponse?> CreateRoomAsync(RoomRequest request)
    {
        var response = await httpClient.PostAsJsonAsync("api/Rooms", request);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<RoomResponse>();
    }

    /// <summary>
    /// Обновляет данные комнаты
    /// </summary>
    public async Task UpdateRoomAsync(int id, RoomRequest request)
    {
        var response = await httpClient.PutAsJsonAsync($"api/Rooms/{id}", request);

        response.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Удаляет комнату по идентификатору
    /// </summary>
    public async Task DeleteRoomAsync(int id)
    {
        var response = await httpClient.DeleteAsync($"api/Rooms/{id}");

        response.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Получает список всех типов комнат
    /// </summary>
    public async Task<List<RoomTypeResponse>> GetRoomTypesAsync()
    {
        return await httpClient.GetFromJsonAsync<List<RoomTypeResponse>>("api/RoomTypes")
            ?? [];
    }

    /// <summary>
    /// Получает список всех бронирований
    /// </summary>
    public async Task<List<BookingResponse>> GetBookingsAsync()
    {
        return await httpClient.GetFromJsonAsync<List<BookingResponse>>("api/Bookings")
            ?? [];
    }

    /// <summary>
    /// Получает бронирование по идентификатору
    /// </summary>
    public async Task<BookingResponse?> GetBookingAsync(int id)
    {
        return await httpClient.GetFromJsonAsync<BookingResponse>($"api/Bookings/{id}");
    }

    /// <summary>
    /// Создает новое бронирование
    /// </summary>
    public async Task<BookingResponse?> CreateBookingAsync(BookingRequest request)
    {
        var response = await httpClient.PostAsJsonAsync("api/Bookings", request);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<BookingResponse>();
    }

    /// <summary>
    /// Обновляет бронирование
    /// </summary>
    public async Task UpdateBookingAsync(int id, BookingRequest request)
    {
        var response = await httpClient.PutAsJsonAsync($"api/Bookings/{id}", request);

        response.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Удаляет бронирование по идентификатору
    /// </summary>
    public async Task DeleteBookingAsync(int id)
    {
        var response = await httpClient.DeleteAsync($"api/Bookings/{id}");

        response.EnsureSuccessStatusCode();
    }


    /// <summary>
    /// Получает клиентов по категории номера
    /// </summary>
    public async Task<List<ClientResponse>> GetClientsByRoomCategoryAsync(RoomCategory category)
    {
        return await httpClient.GetFromJsonAsync<List<ClientResponse>>(
            $"api/Analytics/clients-by-room-category/{category}")
            ?? [];
    }

    /// <summary>
    /// Получает список занятых комнат
    /// </summary>
    public async Task<List<RoomResponse>> GetOccupiedRoomsAsync()
    {
        return await httpClient.GetFromJsonAsync<List<RoomResponse>>(
            "api/Analytics/occupied-rooms")
            ?? [];
    }

    /// <summary>
    /// Получает топ-5 наиболее бронируемых комнат
    /// </summary>
    public async Task<List<TopBookedRoomResponse>> GetTopBookedRoomsAsync()
    {
        return await httpClient.GetFromJsonAsync<List<TopBookedRoomResponse>>(
            "api/Analytics/top-booked-rooms")
            ?? [];
    }

    /// <summary>
    /// Получает количество бронирований по каждой комнате
    /// </summary>
    public async Task<List<RoomBookingCountResponse>> GetBookingCountByRoomAsync()
    {
        return await httpClient.GetFromJsonAsync<List<RoomBookingCountResponse>>(
            "api/Analytics/booking-count-by-room")
            ?? [];
    }

    /// <summary>
    /// Получает топ-5 клиентов по общей стоимости проживания
    /// </summary>
    public async Task<List<TopClientByCostResponse>> GetTopClientsByCostAsync()
    {
        return await httpClient.GetFromJsonAsync<List<TopClientByCostResponse>>(
            "api/Analytics/top-clients-by-cost")
            ?? [];
    }

}