using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Infrastructure.DomainEntities;
using ValidationException = FluentValidation.ValidationException;

namespace TakwinFC.UseCases.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            if (!_validators.Any())
            {
                return await next();
            }

            var context = new ValidationContext<TRequest>(request);

            var validationResults = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            var failures = validationResults
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .ToList();

            if (failures.Any())
            {
                var errors = failures.Select(f => f.ErrorMessage).ToList();

                // Check if TResponse is a ResponseResult type
                var responseType = typeof(TResponse);
                if (responseType.IsGenericType && responseType.GetGenericTypeDefinition() == typeof(ResponseResult<>))
                {
                    var innerType = responseType.GetGenericArguments()[0];
                    var badRequestMethod = responseType.GetMethod("BadRequest", new[] { typeof(List<string>) });

                    if (badRequestMethod != null)
                    {
                        return (TResponse)badRequestMethod.Invoke(null, new object[] { errors })!;
                    }
                }

                throw new ValidationException(failures);
            }

            return await next();
        }
    }

}
