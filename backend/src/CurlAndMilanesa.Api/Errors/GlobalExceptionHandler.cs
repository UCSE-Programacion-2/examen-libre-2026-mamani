using CurlAndMilanesa.Application.Exceptions;
using CurlAndMilanesa.Domain.Common;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using System.Globalization;
using System.Text.Json;

namespace CurlAndMilanesa.Api.Errors
{
  public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
  {
    /// <summary>Escribe el problema HTTP correspondiente a una excepción.</summary>
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
      var (status, code) = exception switch
      {
        NotFoundException => (404, "NOT_FOUND"),
        OutOfStockException => (409, "OUT_OF_STOCK"),
        EmailAlreadyRegisteredException => (409, "EMAIL_TAKEN"),
        InvalidCredentialsException => (401, "INVALID_CREDENTIALS"),
        AccountLockedException => (429, "LOCKED"),
        InvalidRefreshTokenException => (401, "INVALID_REFRESH_TOKEN"),
        EmptyCartException => (422, "EMPTY_CART"),
        InvalidOrderStatusTransitionException => (422, "INVALID_STATUS_TRANSITION"),
        ValidationException => (422, "VALIDATION_ERROR"),
        DomainValidationException domain => (422, domain.Code),
        _ => (500, "INTERNAL_ERROR")
      };
      if (status == 500) logger.LogError("Unhandled exception of type {ExceptionType}; trace {TraceId}", exception.GetType().Name, context.TraceIdentifier);
      var problem = new ProblemDetails { Status = status, Title = status == 500 ? "An unexpected error occurred." : ReasonPhrases.GetReasonPhrase(status), Detail = status == 500 ? null : exception.Message };
      if (exception is ValidationException validation)
      {
        problem.Title = "Solicitud no válida";
        problem.Detail = null;
        problem.Extensions["errors"] = validation.Errors
            .GroupBy(error => string.Join('.', error.PropertyName.Split('.').Select(JsonNamingPolicy.CamelCase.ConvertName)))
            .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray());
      }
      problem.Extensions["code"] = code;
      problem.Extensions["traceId"] = context.TraceIdentifier;
      if (exception is OutOfStockException stock)
      {
        problem.Extensions["productId"] = stock.ProductId;
        problem.Extensions["available"] = stock.Available;
      }
      if (exception is AccountLockedException locked)
      {
        problem.Extensions["retryInSeconds"] = locked.RetryAfterSeconds;
        context.Response.Headers.RetryAfter = locked.RetryAfterSeconds.ToString(CultureInfo.InvariantCulture);
      }
      if (exception is DomainValidationException && code == "VALIDATION_ERROR")
        problem.Extensions["errors"] = new[] { exception.Message };
      context.Response.StatusCode = status;
      await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json", cancellationToken: cancellationToken);
      return true;
    }
  }
}
