using Application.Abstractions.Messaging;
using FluentValidation;
using SharedKernel;

namespace Application.Abstractions.Behaviors;

internal static class ValidationDecorator
{
    internal sealed class CommandHandler<TCommand, TResponse>(
        ICommandHandler<TCommand, TResponse> inner,
        IEnumerable<IValidator<TCommand>> validators)
        : ICommandHandler<TCommand, TResponse>
        where TCommand : ICommand<TResponse>
    {
        public async Task<Result<TResponse>> Handle(TCommand command, CancellationToken cancellationToken)
        {
            ValidationError? error = await ValidateAsync(command, validators, cancellationToken);

            return error is null
                ? await inner.Handle(command, cancellationToken)
                : Result<TResponse>.Failure(error);
        }
    }

    internal sealed class QueryHandler<TQuery, TResponse>(
        IQueryHandler<TQuery, TResponse> inner,
        IEnumerable<IValidator<TQuery>> validators)
        : IQueryHandler<TQuery, TResponse>
        where TQuery : IQuery<TResponse>
    {
        public async Task<Result<TResponse>> Handle(TQuery query, CancellationToken cancellationToken)
        {
            ValidationError? error = await ValidateAsync(query, validators, cancellationToken);

            return error is null
                ? await inner.Handle(query, cancellationToken)
                : Result<TResponse>.Failure(error);
        }
    }

    private static async Task<ValidationError?> ValidateAsync<T>(
        T request,
        IEnumerable<IValidator<T>> validators,
        CancellationToken cancellationToken)
    {
        var context = new ValidationContext<T>(request);
        var failures = new List<FluentValidation.Results.ValidationFailure>();

        foreach (IValidator<T> validator in validators)
        {
            var result = await validator.ValidateAsync(context, cancellationToken);
            failures.AddRange(result.Errors);
        }

        if (failures.Count == 0)
        {
            return null;
        }

        return new ValidationError(failures
            .GroupBy(f => f.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(f => f.ErrorMessage).Distinct().ToArray()));
    }
}
