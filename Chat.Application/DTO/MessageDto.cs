namespace Chat.Application.DTO;

public class MessageDto
{
    public Guid Id { get; set; }
    public Guid SenderId { get; set; }
    public Guid ReceiverId { get; set; }
    public Guid ChatId { get; set; }
    public string CipherText { get; set; }
    public string Nonce { get; set; }
    public string Signature { get; set; }
    public DateTime CreatedOn  { get; set; }
    
    public List<FileMessageDto> Attachments { get; set; }
}