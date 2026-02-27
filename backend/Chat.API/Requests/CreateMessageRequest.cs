using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace Chat.API.Requests;


public class CreateMessageRequest
{
    public Guid ChatId { get; set; }
    public string CipherText { get; set; }
    public string Nonce { get; set; }
    public string Signature { get; set; }
    public List<AttachmentRequest> Attachments { get; set; } = new();
}

public class AttachmentRequest
{
    [FromForm] public IFormFile File { get; set; }
    [FromForm]  public string Nonce { get; set; }
    [FromForm]  public string Tag { get; set; }
}