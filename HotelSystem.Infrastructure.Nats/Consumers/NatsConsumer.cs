using HotelSystem.Application.Contracts.Bookings;
using HotelSystem.Application.Contracts.Clients;
using HotelSystem.Application.Contracts.Generator;
using HotelSystem.Application.Contracts.Rooms;
using HotelSystem.Application.Contracts.RoomTypes;
using HotelSystem.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NATS.Client.Core;

namespace HotelSystem.Infrastructure.Nats.Consumers;

public class NatsConsumer : BackgroundService
{
    private readonly INatsClient _nats;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<NatsConsumer> _logger;

    public NatsConsumer(
        INatsClient nats,
        IServiceScopeFactory scopeFactory,
        ILogger<NatsConsumer> logger)
    {
        _nats = nats;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.WhenAll(
            RunWithRetryAsync(ConsumeClientsAsync, stoppingToken),
            RunWithRetryAsync(ConsumeRoomTypesAsync, stoppingToken),
            RunWithRetryAsync(ConsumeRoomsAsync, stoppingToken),
            RunWithRetryAsync(ConsumeBookingsAsync, stoppingToken));
    }
    private async Task RunWithRetryAsync(
        Func<CancellationToken, Task> consume,
        CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                await consume(cancellationToken);

                if (!cancellationToken.IsCancellationRequested)
                {
                    _logger.LogWarning("NATS subscription stopped. Restarting in 5 seconds");
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "NATS connection or subscription failed. Retrying in 5 seconds");
            }

            await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);
        }
    }

    private async Task ConsumeClientsAsync(CancellationToken cancellationToken)
    {
        await foreach (var message in _nats.SubscribeAsync<ClientRequest>(
            "hotel.clients",
            cancellationToken: cancellationToken))
        {
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();

                var service = scope.ServiceProvider
                    .GetRequiredService<ICrudService<ClientRequest, ClientResponse>>();

                var request = message.Data
                    ?? throw new InvalidOperationException("Received an empty message.");

                var result = await service.AddAsync(request);

                await message.ReplyAsync(
                    new GeneratorResponse { Success = true, Id = result.Id },
                    cancellationToken: cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error creating client");

                await message.ReplyAsync(
                    new GeneratorResponse { Success = false, Error = ex.Message },
                    cancellationToken: cancellationToken);
            }
        }
    }

    private async Task ConsumeRoomTypesAsync(CancellationToken cancellationToken)
    {
        await foreach (var message in _nats.SubscribeAsync<RoomTypeRequest>(
            "hotel.roomtypes",
            cancellationToken: cancellationToken))
        {
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();

                var service = scope.ServiceProvider
                    .GetRequiredService<ICrudService<RoomTypeRequest, RoomTypeResponse>>();

                var request = message.Data
                    ?? throw new InvalidOperationException("Received an empty message.");

                var result = await service.AddAsync(request);

                await message.ReplyAsync(
                    new GeneratorResponse { Success = true, Id = result.Id },
                    cancellationToken: cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error creating room type");

                await message.ReplyAsync(
                    new GeneratorResponse { Success = false, Error = ex.Message },
                    cancellationToken: cancellationToken);
            }
        }
    }

    private async Task ConsumeRoomsAsync(CancellationToken cancellationToken)
    {
        await foreach (var message in _nats.SubscribeAsync<RoomRequest>(
            "hotel.rooms",
            cancellationToken: cancellationToken))
        {
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();

                var service = scope.ServiceProvider
                    .GetRequiredService<ICrudService<RoomRequest, RoomResponse>>();

                var request = message.Data
                    ?? throw new InvalidOperationException("Received an empty message.");

                var result = await service.AddAsync(request);

                await message.ReplyAsync(
                    new GeneratorResponse { Success = true, Id = result.Id },
                    cancellationToken: cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error creating room");

                await message.ReplyAsync(
                    new GeneratorResponse { Success = false, Error = ex.Message },
                    cancellationToken: cancellationToken);
            }
        }
    }

    private async Task ConsumeBookingsAsync(CancellationToken cancellationToken)
    {
        await foreach (var message in _nats.SubscribeAsync<BookingRequest>(
            "hotel.bookings",
            cancellationToken: cancellationToken))
        {
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();

                var service = scope.ServiceProvider
                    .GetRequiredService<IBookingService>();

                var request = message.Data
                    ?? throw new InvalidOperationException("Received an empty message.");

                var result = await service.AddAsync(request);

                await message.ReplyAsync(
                    new GeneratorResponse { Success = true, Id = result.Id },
                    cancellationToken: cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error creating booking");

                await message.ReplyAsync(
                    new GeneratorResponse { Success = false, Error = ex.Message },
                    cancellationToken: cancellationToken);
            }
        }
    }
}