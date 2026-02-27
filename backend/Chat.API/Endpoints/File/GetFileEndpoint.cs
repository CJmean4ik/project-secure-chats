using Chat.API.Requests;
using Chat.Application.Queries.GetFileMessage;
using FastEndpoints;
using MediatR;
using Shared.Abstractions;

namespace Chat.API.Endpoints.File;

public class GetFileEndpoint : Endpoint<GetFileRequest>
{
    private readonly IMediator mediator;

    public GetFileEndpoint(IMediator mediator)
    {
        this.mediator = mediator;
    }

    public override void Configure()
    {
        Get("api/v1/file/{fileId}");
    }

    public override async Task HandleAsync(GetFileRequest req, CancellationToken ct)
    {
        var query = new GetFileMessageQuery
        {
            FileId = Route<Guid>("fileId"),
        };
        
        var result = await mediator.Send(query, ct);
        if (result.IsFailure)
        {
            var errorResponse = BaseResponse.CreateError(result.Error!, "Виникли помилки(-а) під час отримання файлу");
            await Send.ResponseAsync(errorResponse,400, ct);
            return;
        }

        await Send.BytesAsync(result.Value!, cancellation: ct);
    }
}