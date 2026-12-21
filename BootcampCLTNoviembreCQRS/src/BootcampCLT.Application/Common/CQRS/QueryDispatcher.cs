using BootcampCLT.Application.Behaviors;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using FluentValidation;

namespace BootcampCLT.Application.Common.CQRS;

// Fuente: https://arg.software/blog/cqrs-without-mediatr/
public class QueryDispatcher(
    IServiceProvider sp,
    ILogger<QueryDispatcher> logger) : IQueryDispatcher
{
    public Task<TResponse> Dispatch<TQuery, TResponse>(
        TQuery query, 
        CancellationToken ct)
        where TQuery : IQuery<TResponse>
    {
        // Registra la ejecución del query y delega su procesamiento al Handler correspondiente.
        return RequestLogging.ExecuteAsync(
            typeof(TQuery).Name,
            logger,
            async () =>
            {
                await RequestValidation.ValidateAsync(
                    query,
                    sp.GetServices<IValidator<TQuery>>(),
                    ct);

                var handler = sp.GetRequiredService<IQueryHandler<TQuery, TResponse>>();
                return await handler.Handle(query, ct);
            });
    }
}