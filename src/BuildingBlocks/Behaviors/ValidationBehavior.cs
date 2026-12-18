using FluentValidation;
using MediatR;

namespace MicroShop.BuildingBlocks.Behaviors;

/// <summary>
/// Validates requests before they reach their handlers.
/// Throws a <see cref="ValidationException"/> when validation fails.
/// </summary>
public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        // Remove duplicate validators registered by multiple assemblies.
        var distinct = validators.GroupBy(v => v.GetType()).Select(g => g.First()).ToList();
        if (distinct.Count == 0)
        {
            return await next(cancellationToken);
        }

        var context = new ValidationContext<TRequest>(request);
        var results = await Task.WhenAll(distinct.Select(v => v.ValidateAsync(context, cancellationToken)));
        var failures = results.SelectMany(r => r.Errors).Where(f => f is not null).ToList();

        if (failures.Count > 0)
        {
            throw new ValidationException(failures);
        }

        return await next(cancellationToken);
    }
}
