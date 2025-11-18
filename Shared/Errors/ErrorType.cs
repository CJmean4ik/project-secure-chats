namespace Shared.Domain.Errors;

public enum ErrorType
{
    Validation,
    Domain,
    Application,
    Infrastructure,
    Api,
    Server,
    Unauthorized
}