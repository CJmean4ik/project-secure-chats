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
}