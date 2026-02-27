using Shared.Commands;
using Shared.Result;

namespace Chat.Application.Commands.ToggleMuteChat;

public class ToggleMuteChatCommand : ICommand<Result>
{
    public Guid ChatId { get; set; }
}