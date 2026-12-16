using Bogus;
using HotelSystem.Application.Contracts.Bookings;
using HotelSystem.Application.Contracts.Clients;
using HotelSystem.Application.Contracts.Generator;
using HotelSystem.Application.Contracts.Rooms;
using HotelSystem.Application.Contracts.RoomTypes;
using HotelSystem.Domain.Shared.Enums;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NATS.Client.Core;

namespace HotelSystem.Generator.Nats;

public class Worker(
    INatsClient nats,
    ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        logger.LogInformation("Hotel data generator started.");

        try
        {
            await GenerateDataAsync(stoppingToken);

            logger.LogInformation("Hotel data generation completed.");
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Завершение работы приложения
        }
    }

    private async Task GenerateDataAsync(CancellationToken cancellationToken)
    {
        var faker = new Faker("ru");

        var roomTypeIds = new List<int>();
        var clientIds = new List<int>();
        var roomIds = new List<int>();

        // Генерация типов номеров
        foreach (var category in Enum.GetValues<RoomCategory>())
        {
            var request = new RoomTypeRequest
            {
                Category = category,
                Area = faker.Random.Double(18, 60),
                BedCount = faker.Random.Int(1, 4),
                HasBathOrShower = faker.Random.Bool(),
                PricePerDay = faker.Random.Int(1500, 15000)
            };

            var id = await SendAsync("hotel.roomtypes", request, cancellationToken);
            roomTypeIds.Add(id);
        }

        // Генерация клиентов
        for (var i = 0; i < 20; i++)
        {
            var request = new ClientRequest
            {
                PassportNumber = faker.Random.Replace("##########"),
                LastName = faker.Name.LastName(),
                FirstName = faker.Name.FirstName(),
                Patronymic = faker.Name.FirstName(),
                BirthDate = faker.Date.Between(
                    new DateTime(1950, 1, 1),
                    new DateTime(2005, 12, 31)),
                Citizenship = "Российская Федерация"
            };

            var id = await SendAsync("hotel.clients", request, cancellationToken);
            clientIds.Add(id);
        }

        // Генерация номеров
        for (var i = 0; i < 30; i++)
        {
            var floor = i / 10 + 1;
            var roomNumber = floor * 100 + (i % 10);

            var request = new RoomRequest
            {
                RoomNumber = roomNumber,
                Floor = floor,
                HasBalcony = faker.Random.Bool(),
                RoomTypeId = faker.PickRandom(roomTypeIds)
            };

            var id = await SendAsync("hotel.rooms", request, cancellationToken);
            roomIds.Add(id);
        }

        // Генерация бронирований
        for (var i = 0; i < 40; i++)
        {
            var request = new BookingRequest
            {
                ClientId = faker.PickRandom(clientIds),
                RoomId = faker.PickRandom(roomIds),
                CheckInDate = faker.Date.Between(
                    DateTime.Today,
                    DateTime.Today.AddDays(180)),
                NumberOfDays = faker.Random.Int(1, 14)
            };

            await SendAsync("hotel.bookings", request, cancellationToken);
        }
    }

    private async Task<int> SendAsync<TRequest>(
        string subject,
        TRequest request,
        CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            NatsMsg<GeneratorResponse> reply;

            try
            {
                reply = await nats.RequestAsync<TRequest, GeneratorResponse>(
                    subject,
                    request,
                    cancellationToken: cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogWarning(
                    ex,
                    "Could not send request to {Subject}. Retrying in 5 seconds.",
                    subject);

                await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);
                continue;
            }

            var response = reply.Data
                ?? throw new InvalidOperationException("Received an empty response from server.");

            if (!response.Success)
            {
                throw new InvalidOperationException(
                    $"Server failed to process request: {response.Error}");
            }

            return response.Id
                ?? throw new InvalidOperationException(
                    "Server did not return the ID of the created entity.");
        }

        throw new OperationCanceledException(cancellationToken);
    }
}
