using FastEndpoints;
using Identity.Application.Contracts;
using Microsoft.AspNetCore.Http;
using Shared.Abstractions;

namespace Chat.API.Preprocessors;

public class CsrfPreprocess<TRequest> : IPreProcessor<TRequest>
{
    private readonly IUserGuardContext _guard;

    public CsrfPreprocess(IUserGuardContext guard)
    {
        _guard = guard;
    }

    public async Task PreProcessAsync(IPreProcessorContext<TRequest> context, CancellationToken ct)
    {
        var httpContext = context.HttpContext;
        var result = _guard.ValidateCsrfToken();

        if (result.IsFailure)
        {
            BaseResponse.CreateError(result.Error, "Валідація не пройшлла");
            httpContext.Response.Clear();
            httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
            await httpContext.Response.WriteAsJsonAsync(result, ct);
            
            httpContext.MarkResponseStart();
        }
    }
}