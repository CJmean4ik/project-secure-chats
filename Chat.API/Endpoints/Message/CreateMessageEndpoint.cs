using Chat.API.Preprocessors;
using Chat.API.Requests;
using Chat.Application.Commands.CreateMessage;
using Chat.Application.DTO;
using FastEndpoints;
using Identity.Application.Contracts;
using MediatR;
using Shared.Abstractions;

namespace Chat.API.Endpoints.Message;

public class CreateMessageEndpoint : Endpoint<CreateMessageRequest>
{
    private readonly IMediator _mediator;
    private readonly IUserGuardContext _guard;
    public CreateMessageEndpoint(IMediator mediator, IUserGuardContext guard)
    {
        _mediator = mediator;
        _guard = guard;
    }

    public override void Configure()
    {
        Post("/api/v1/message");
        PreProcessors(new CsrfPreprocess<CreateMessageRequest>(_guard));
        AllowFileUploads();
    }
    
   public override async Task HandleAsync(CreateMessageRequest req, CancellationToken ct)
    {
        var attachments = MapAttachmentsFromForm();

        var query = new CreateMessageCommand()
        {
            ChatId = req.ChatId,
            CipherText = req.CipherText,
            Nonce = req.Nonce,
            Signature = req.Signature,
            Attachments = new List<MessageAttachment>()
        };
        
        foreach (var attachment in attachments)
        {
            using var ms = new MemoryStream();
            await attachment.File.CopyToAsync(ms, ct);
        
            query.Attachments.Add(new MessageAttachment
            {
                CipherByte = ms.ToArray(),
                Nonce = attachment.Nonce,
                Tag = attachment.Tag,
                Size = attachment.File.Length,
                FileName = attachment.File.FileName,
                Mime = attachment.File.ContentType
            });
        }
        
        var result = await _mediator.Send(query, ct);
    
        if (result.IsFailure)
        {
            await Send.ResponseAsync(BaseResponse.CreateError(result.Error!, "Виникли помилки(-а) під час створення повідомлення"), 400, ct);
            return;
        }

        await Send.ResponseAsync(BaseResponse<MessageDto>.CreateSuccess("Повідомлення успішно створене", result.Value!), 200, ct);
    }
   
    private List<AttachmentRequest> MapAttachmentsFromForm()
    {
        var list = new List<AttachmentRequest>();
        int i = 0;
        while (HttpContext.Request.Form.ContainsKey($"Attachments[{i}].Tag"))
        {
            var file = HttpContext.Request.Form.Files.GetFile($"Attachments[{i}].File");
        
            if (file != null)
            {
                list.Add(new AttachmentRequest
                {
                    Tag = HttpContext.Request.Form[$"Attachments[{i}].Tag"]!,
                    Nonce = HttpContext.Request.Form[$"Attachments[{i}].Nonce"]!,
                    File = file
                });
            }
            i++;
        }
        return list;
    }
}