using FastEndpoints;
using Shared.Abstractions;

namespace Identity.API.Endpoints;

public class AuthMeEndpoint : EndpointWithoutRequest
{
    public override void Configure()
    {
        Get("api/v1/user/me");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
       var identity = HttpContext.User.Identity;
       if (identity == null)
       {
           await Send.ResponseAsync("Ви не аутентифіковані!",401, ct);
           return;
       }

       if (identity.IsAuthenticated)
       {
           await Send.ResponseAsync("Ви аутентифіковані!",200, ct);
           return;
       }
       
       await Send.ResponseAsync("Ви не аутентифіковані!",401, ct);
    }
}