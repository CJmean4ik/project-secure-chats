namespace Chat.Infrastructure.Notifications;

public interface INotifier
{
    Task NotifyAsync<TData>(NotificationCode code, string group, TData data);
}