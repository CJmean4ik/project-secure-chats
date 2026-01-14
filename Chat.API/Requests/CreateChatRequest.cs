namespace Chat.API.Requests;

public sealed class CreateChatRequest
{
    public Guid RecipientId { get; set; }
    public string RecipientName { get; set; }
    public string CreatorName { get; set; }
}