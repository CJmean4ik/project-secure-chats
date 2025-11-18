namespace Shared.Domain.Errors;

public static class ErrorBuilder
{
    public static Error CreateDomain(string message, string detail)         => new Error(message, detail, ErrorType.Domain);
    
    public static Error CreateValidation(string message, string detail)     => new Error(message, detail, ErrorType.Validation);
    
    public static Error CreateApplication(string message, string detail)    => new Error(message, detail, ErrorType.Application);
    
    public static Error CreateInfrastructure(string message, string detail) => new Error(message, detail, ErrorType.Infrastructure);
    
    public static Error CreateApi(string message, string detail)            => new Error(message, detail, ErrorType.Api);
    
    public static Error CreateServer(string message, string detail)         => new Error(message, detail, ErrorType.Server);
    
    public static Error CreateUnauthorized(string message, string detail)   => new Error(message, detail, ErrorType.Unauthorized);
}