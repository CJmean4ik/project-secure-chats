namespace Chat.API.Requests;

public class GetMessageRequest
{
    public Guid ChatId { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}