using FluentValidation;
using MediatR;
using Shared.Errors;
using Shared.Result;

namespace Identity.Application.Contracts;

public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TResponse : Result
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }
    
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (!_validators.Any()) return await next(cancellationToken);

        var error = ErrorBuilder.CreateValidation("Помилка валідація", "Перевірте правильність ведених даних");

        foreach (var validator in _validators)
        {
            var result = await validator.ValidateAsync(request, cancellationToken);
            
            if (result.IsValid) continue;
            foreach (var validationFailure in result.Errors)
            {
                error.AddField(validationFailure.PropertyName, validationFailure.ErrorMessage);
            }
        }

        if (error.Fields.Any())
        {
            var result = Result.Failure(error);
            return (TResponse)result;
        }
        
        return await next(cancellationToken);
    }
}