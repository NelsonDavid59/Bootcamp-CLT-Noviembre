using BootcampCLT.Application.Behaviors;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using FluentValidation;

namespace BootcampCLT.Application.Common.CQRS;

// Fuente: https://arg.software/blog/cqrs-without-mediatr/
public class CommandDispatcher(
    IServiceProvider sp,
    ILogger<CommandDispatcher> logger) : ICommandDispatcher
{
    public Task Dispatch<TCommand>(TCommand command, CancellationToken ct)
        where TCommand : ICommand
    {
        var handler = sp.GetRequiredService<ICommandHandler<TCommand>>();
        
        // Registra la ejecución del comando y delega su procesamiento al Handler correspondiente.
        return RequestLogging.ExecuteAsync(
            typeof(TCommand).Name,
            logger,
            async () =>
            {
                await RequestValidation.ValidateAsync(
                    command,
                    sp.GetServices<IValidator<TCommand>>(),
                    ct);

                var handler = sp.GetRequiredService<ICommandHandler<TCommand>>();
                await handler.Handle(command, ct);
            });
    }

    public Task<TResponse> Dispatch<TCommand, TResponse>(
        TCommand command, 
        CancellationToken ct)
        where TCommand : ICommand<TResponse>
    {
        var handler = sp.GetRequiredService<ICommandHandler<TCommand, TResponse>>();
        
        // Registra la ejecución del comando y delega su procesamiento al Handler correspondiente.
        return RequestLogging.ExecuteAsync(
            typeof(TCommand).Name,
            logger,
            async () =>
            {
                await RequestValidation.ValidateAsync(
                    command,
                    sp.GetServices<IValidator<TCommand>>(),
                    ct);

                var handler = sp.GetRequiredService<ICommandHandler<TCommand, TResponse>>();
                return await handler.Handle(command, ct);
            });
    }
}