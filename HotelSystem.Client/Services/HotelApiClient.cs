using System.Net.Http.Json;
using HotelSystem.Application.Contracts.Clients;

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
}