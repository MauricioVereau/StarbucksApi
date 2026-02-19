using System.ComponentModel.DataAnnotations;
using Core.mediatOR.Contracts;
using Core.MediatOR.Contracts;
using FluentValidation;
using FluentValidation.Results;
using Starbucks.Application.Exceptions;

namespace Starbucks.Application.Abstractions;

public class ValidationBehavior<TRequest, TResponse> : IPipeLineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
    {
        if (!_validators.Any()) return await next();

        var context = new ValidationContext<TRequest>(request);

        var validationErrors = _validators
        .Select(validators => validators.Validate(context))
        .Where(ValidationResult => ValidationResult.Errors.Any())
        .SelectMany(ValidationResult => ValidationResult.Errors)
        .Select(ValidationFailure => new ValidationError(
            ValidationFailure.PropertyName,
            ValidationFailure.ErrorMessage
        )).ToList();

        if (validationErrors.Any())
        {
            throw new Exceptions.ValidationException(validationErrors);
        }

        return await next();

    }
}
