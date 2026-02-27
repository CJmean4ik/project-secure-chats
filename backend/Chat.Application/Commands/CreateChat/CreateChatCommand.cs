using Chat.Application.DTO;
using Shared.Commands;
using Shared.Result;

namespace Chat.Application.Commands.CreateChat;

public sealed class CreateChatCommand : ICommand<Result<ChatDto>>
{
    public Guid RecipientId { get; set; }
    public string RecipientName { get; set; }
    public string CreatorName { get; set; }
    
    public CreateChatCommand(Guid recipientId, string recipientName, string creatorName)
    {
        RecipientId = recipientId;
        RecipientName = recipientName;
        CreatorName = creatorName;
    }
}