using Chat.Domain.Entities;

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

    public static MessageDto MapFrom(Message message)
    {
        return new MessageDto
        {
            Id = message.Id,
            SenderId = message.SenderId,
            ReceiverId = message.ReceiverId,
            ChatId = message.ChatId,
            CipherText = message.CipherText,
            Nonce = message.Nonce,
            Signature = message.Signature,
            CreatedOn = message.CreatedOn,
            Attachments = message.Attachments.Select(FileMessageDto.MapFrom).ToList()
        };
    }
}