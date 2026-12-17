using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace HotelSystem.Generator.Nats;

/// <summary>
/// Фоновый сервис, управляющий процессом генерации и отправки данных гостиницы
/// </summary>
public class Worker(
    HotelDataGenerator dataGenerator,
    NatsRequestSender requestSender,
    ILogger<Worker> logger) : BackgroundService
{
    /// <summary>
    /// Выполняет генерацию и отправку тестовых данных
    /// </summary>
    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        logger.LogInformation("Hotel data generator started.");

        try
        {
            await GenerateDataAsync(stoppingToken);

            logger.LogInformation("Hotel data generation completed.");
        }
        catch (GeneratorBusinessException ex)
        {
            logger.LogError(
                ex,
                "Data generation stopped because the server rejected a request.");
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Hotel data generator stopped.");
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "Hotel data generator failed.");
            throw;
        }
    }

    private async Task GenerateDataAsync(CancellationToken cancellationToken)
    {
        var roomTypeIds = new List<int>();
        var clientIds = new List<int>();
        var roomIds = new List<int>();

        foreach (var request in dataGenerator.GenerateRoomTypes())
        {
            var id = await requestSender.SendAsync(
                "hotel.roomtypes",
                request,
                cancellationToken);

            roomTypeIds.Add(id);
        }

        foreach (var request in dataGenerator.GenerateClients())
        {
            var id = await requestSender.SendAsync(
                "hotel.clients",
                request,
                cancellationToken);

            clientIds.Add(id);
        }

        foreach (var request in dataGenerator.GenerateRooms(roomTypeIds))
        {
            var id = await requestSender.SendAsync(
                "hotel.rooms",
                request,
                cancellationToken);

            roomIds.Add(id);
        }

        foreach (var request in dataGenerator.GenerateBookings(clientIds, roomIds))
        {
            await requestSender.SendAsync(
                "hotel.bookings",
                request,
                cancellationToken);
        }
    }
}