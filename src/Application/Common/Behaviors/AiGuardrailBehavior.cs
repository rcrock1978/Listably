using System.Text.RegularExpressions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Listably.Application.Common.Behaviors;

public partial class AiGuardrailBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<AiGuardrailBehavior<TRequest, TResponse>> _logger;

    public AiGuardrailBehavior(ILogger<AiGuardrailBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // Scan request string properties for PII patterns
        foreach (var prop in typeof(TRequest).GetProperties())
        {
            if (prop.PropertyType != typeof(string)) continue;
            var value = prop.GetValue(request) as string;
            if (string.IsNullOrEmpty(value)) continue;

            // Redact emails
            if (EmailRegex().IsMatch(value))
            {
                prop.SetValue(request, EmailRegex().Replace(value, "[EMAIL REDACTED]"));
                _logger.LogWarning("PII redacted from {Request}.{Prop}: email", typeof(TRequest).Name, prop.Name);
            }

            // Redact phone numbers
            if (PhoneRegex().IsMatch(value))
            {
                prop.SetValue(request, PhoneRegex().Replace(value, "[PHONE REDACTED]"));
                _logger.LogWarning("PII redacted from {Request}.{Prop}: phone", typeof(TRequest).Name, prop.Name);
            }

            // Redact SSN patterns
            if (SsnRegex().IsMatch(value))
            {
                prop.SetValue(request, SsnRegex().Replace(value, "[SSN REDACTED]"));
                _logger.LogWarning("PII redacted from {Request}.{Prop}: SSN", typeof(TRequest).Name, prop.Name);
            }
        }

        return await next();
    }

    [GeneratedRegex(@"\b[\w\.-]+@[\w\.-]+\.\w+\b")]
    private static partial Regex EmailRegex();

    [GeneratedRegex(@"\b\d{3}[-.]?\d{3}[-.]?\d{4}\b")]
    private static partial Regex PhoneRegex();

    [GeneratedRegex(@"\b\d{3}-\d{2}-\d{4}\b")]
    private static partial Regex SsnRegex();
}
