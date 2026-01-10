using FastEndpoints;
using Identity.Infrastructure.Guards;
using Microsoft.AspNetCore.Http;
using Shared.Abstractions;

namespace Identity.API.Preprocessors;

public class CsrfPreprocess : IPreProcessor<EmptyRequest>
{
    private readonly UserGuard _guard;

    public CsrfPreprocess(UserGuard guard)
    {
        _guard = guard;
    }
    
    public async Task PreProcessAsync(IPreProcessorContext<EmptyRequest> context, CancellationToken ct)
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