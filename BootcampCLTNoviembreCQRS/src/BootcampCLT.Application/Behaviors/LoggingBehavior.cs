using System.Diagnostics;
using FluentValidation;
using Microsoft.Extensions.Logging;
using BootcampCLT.Domain.Shared.Exceptions;

namespace BootcampCLT.Application.Behaviors;

internal static class RequestLogging
{
    public static Task ExecuteAsync(
        string requestName,
        ILogger logger,
        Func<Task> next)
    {
        return ExecuteAsync<bool>(requestName, logger, async () =>
        {
            await next();
            return true;
        });
    }

    public static async Task<TResponse> ExecuteAsync<TResponse>(
        string requestName,
        ILogger logger,
        Func<Task<TResponse>> next)
    {
        var started = Stopwatch.GetTimestamp();

        logger.LogDebug("Ejecutando {Request}", requestName);

        try
        {
            var response = await next();

            logger.LogDebug(
                "{Request} completado en {ElapsedMs:N1} ms",
                requestName,
                Stopwatch.GetElapsedTime(started).TotalMilliseconds);

            return response;
        }
        catch (Exception ex) when (
            ex is ValidationException or DomainException or NotFoundException)
        {
            logger.LogDebug(
                "{Request} rechazado en {ElapsedMs:N1} ms: {Reason}",
                requestName,
                Stopwatch.GetElapsedTime(started).TotalMilliseconds,
                ex.Message);

            throw;
        }
        catch
        {
            logger.LogDebug(
                "{Request} falló en {ElapsedMs:N1} ms",
                requestName,
                Stopwatch.GetElapsedTime(started).TotalMilliseconds);

            throw;
        }
    }
}