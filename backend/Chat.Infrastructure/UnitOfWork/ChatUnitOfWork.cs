using Chat.Infrastructure.Context;
using Identity.Infrastructure.UoW;

namespace Chat.Infrastructure.UnitOfWork;

public sealed class ChatUnitOfWork : UnitOfWork<ChatDbContext>, IChatUnitOfWork 
{
    public ChatUnitOfWork(ChatDbContext context) : base(context) { }
}