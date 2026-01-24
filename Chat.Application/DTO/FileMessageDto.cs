namespace Chat.Application.DTO;

public class FileMessageDto
{
    public Guid Id { get; set; }
    public string Nonce { get; set; }
    public string Tag { get; set; }
    public string Name { get; set; }
    public string Mime { get; set; }
    public long Size { get; set; }
}