using Chat.Application.DTO;
using Shared.Result;
using Shared.Commands;

namespace Chat.Application.Commands.CreateMessage;

public class CreateMessageCommand : ICommand<Result<MessageDto>>
{
    public Guid ChatId { get; set; }
    public string CipherText { get; set; }
    public string Nonce { get; set; }
    public string Signature { get; set; }
    
    public List<MessageAttachment> Attachments { get; set; }
}

public class MessageAttachment
{
    public byte[] CipherByte { get; set; }
    public string Nonce { get; set; }
    public string Tag { get; set; }
    public long Size { get; set; }
    public string FileName { get; set; }
    public string Mime { get; set; }
}