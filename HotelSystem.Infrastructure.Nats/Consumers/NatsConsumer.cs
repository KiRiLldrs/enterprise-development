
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

/// <summary>
/// Потребитель сообщений NATS для создания сущностей гостиницы
/// </summary>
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

    /// <summary>
    /// Запускает обработку сообщений из всех подписок NATS
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.WhenAll(
            RunWithRetryAsync(
                token => ConsumeAsync<ClientRequest>(
                    "hotel.clients",
                    async (provider, request) =>
                    {
                        var service = provider
                            .GetRequiredService<ICrudService<ClientRequest, ClientResponse>>();

                        var result = await service.AddAsync(request);
                        return result.Id;
                    },
                    token),
                stoppingToken),

            RunWithRetryAsync(
                token => ConsumeAsync<RoomTypeRequest>(
                    "hotel.roomtypes",
                    async (provider, request) =>
                    {
                        var service = provider
                            .GetRequiredService<ICrudService<RoomTypeRequest, RoomTypeResponse>>();

                        var result = await service.AddAsync(request);
                        return result.Id;
                    },
                    token),
                stoppingToken),

            RunWithRetryAsync(
                token => ConsumeAsync<RoomRequest>(
                    "hotel.rooms",
                    async (provider, request) =>
                    {
                        var service = provider
                            .GetRequiredService<ICrudService<RoomRequest, RoomResponse>>();

                        var result = await service.AddAsync(request);
                        return result.Id;
                    },
                    token),
                stoppingToken),

            RunWithRetryAsync(
                token => ConsumeAsync<BookingRequest>(
                    "hotel.bookings",
                    async (provider, request) =>
                    {
                        var service = provider.GetRequiredService<IBookingService>();

                        var result = await service.AddAsync(request);
                        return result.Id;
                    },
                    token),
                stoppingToken));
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
                    _logger.LogWarning(
                        "NATS subscription stopped. Restarting in 5 seconds");
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "NATS connection or subscription failed. Retrying in 5 seconds");
            }

            await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);
        }
    }

    private async Task ConsumeAsync<TRequest>(
        string subject,
        Func<IServiceProvider, TRequest, Task<int>> createAsync,
        CancellationToken cancellationToken)
        where TRequest : class
    {
        await foreach (var message in _nats.SubscribeAsync<TRequest>(
            subject,
            cancellationToken: cancellationToken))
        {
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();

                var request = message.Data
                    ?? throw new InvalidOperationException("Received an empty message.");

                var id = await createAsync(scope.ServiceProvider, request);

                await message.ReplyAsync(
                    new GeneratorResponse { Success = true, Id = id },
                    cancellationToken: cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(
                    ex,
                    "Error processing message from {Subject}",
                    subject);

                await message.ReplyAsync(
                    new GeneratorResponse { Success = false, Error = ex.Message },
                    cancellationToken: cancellationToken);
            }
        }
    }
}