using FluentValidation;
using FluentValidation.Results;

namespace BootcampCLT.Application.Behaviors;

/// <summary>
/// Intercepta TODOS los requests y ejecuta sus validadores antes del handler.
/// Los handlers quedan libres de validacion de formato (preocupacion transversal).
/// </summary>
internal static class RequestValidation
{
    public static async Task ValidateAsync<TRequest>(
        TRequest request,
        IEnumerable<IValidator<TRequest>> validators,
        CancellationToken ct)
    {
        var failures = new List<ValidationFailure>();

        foreach (var validator in validators)
        {
            var context = new ValidationContext<TRequest>(request);
            var result = await validator.ValidateAsync(context, ct);
            failures.AddRange(result.Errors);
        }

        if (failures.Count > 0)
        {
            throw new ValidationException(failures);
        }
    }
}