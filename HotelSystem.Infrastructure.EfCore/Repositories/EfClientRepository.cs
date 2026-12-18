using HotelSystem.Domain.Models;
using HotelSystem.Domain.Repositories;
using HotelSystem.Infrastructure.EfCore.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelSystem.Infrastructure.EfCore.Repositories;

/// <summary>
/// Репозиторий клиентов гостиницы с хранением данных в базе PostgreSQL
/// </summary>
public class EfClientRepository(HotelDbContext context) : IRepository<Client>
{
    /// <inheritdoc />
    public async Task<List<Client>> GetAllAsync() =>
        await context.Clients
            .OrderBy(client => client.Id)
            .ToListAsync();

    /// <inheritdoc />
    public async Task<Client?> GetByIdAsync(int id) =>
        await context.Clients.FirstOrDefaultAsync(client => client.Id == id);

    /// <inheritdoc />
    public async Task<Client> AddAsync(Client client)
    {
        await context.Clients.AddAsync(client);
        await context.SaveChangesAsync();

        return client;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(int id, Client client)
    {
        var existingClient = await GetByIdAsync(id);

        if (existingClient is null)
        {
            return false;
        }

        existingClient.PassportNumber = client.PassportNumber;
        existingClient.LastName = client.LastName;
        existingClient.FirstName = client.FirstName;
        existingClient.Patronymic = client.Patronymic;
        existingClient.BirthDate = client.BirthDate;
        existingClient.Citizenship = client.Citizenship;

        await context.SaveChangesAsync();

        return true;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id)
    {
        var client = await GetByIdAsync(id);

        if (client is null)
        {
            return false;
        }

        context.Clients.Remove(client);
        await context.SaveChangesAsync();

        return true;
    }
}