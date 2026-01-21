using Shared.Commands;
using Shared.Result;

namespace Chat.Application.Commands.TogglePinChat;

public class TogglePinChatCommand : ICommand<Result>
{
    public Guid ChatId { get; set; }
}