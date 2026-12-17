using HotelSystem.Application.Contracts.Generator;
using Microsoft.Extensions.Logging;
using NATS.Client.Core;

namespace HotelSystem.Generator.Nats;

/// <summary>
/// Отправитель запросов серверу гостиницы через NATS
/// </summary>
public class NatsRequestSender(
    INatsClient nats,
    ILogger<NatsRequestSender> logger)
{
    /// <summary>
    /// Отправляет запрос и возвращает идентификатор созданной записи
    /// </summary>
    public async Task<int> SendAsync<TRequest>(
        string subject,
        TRequest request,
        CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                var reply = await nats.RequestAsync<TRequest, GeneratorResponse>(
                    subject,
                    request,
                    cancellationToken: cancellationToken);

                var response = reply.Data
                    ?? throw new InvalidOperationException(
                        "Received an empty response from server.");

                if (!response.Success)
                {
                    throw new GeneratorBusinessException(
                        $"Server failed to process request: {response.Error}");
                }

                return response.Id
                    ?? throw new InvalidOperationException(
                        "Server did not return the ID of the created entity.");
            }
            catch (GeneratorBusinessException)
            {
                throw;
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
            }
        }

        throw new OperationCanceledException(cancellationToken);
    }
}

/// <summary>
/// Исключение, возникающее при отказе сервера обработать запрос генератора
/// </summary>
public class GeneratorBusinessException(string message) : Exception(message);