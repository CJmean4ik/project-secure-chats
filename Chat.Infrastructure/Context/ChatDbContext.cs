using Chat.Domain.Entities;
using Chat.Infrastructure.Interceptors;
using Microsoft.EntityFrameworkCore;
using Shared.Abstractions;

namespace Chat.Infrastructure.Context;

public class ChatDbContext : BaseModuleContext<ChatAuditInterceptor>
{
    public DbSet<Domain.Aggregates.Chat> Chats { get; set; }
    public DbSet<Message> Messages { get; set; }
    
    public ChatDbContext(ChatAuditInterceptor interceptor, DbContextOptions options) : base(interceptor, options)
    {
    }
}