namespace Chat.Application.DTO;

public sealed class ChatCreatedDto
{
    public string CreatorName { get; set; }
    public DateTime CreatedOn { get; set; }
    public ChatDto Chat { get; set; }
}