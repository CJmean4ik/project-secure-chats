using Chat.Domain.Entities;

namespace Chat.Application.DTO;

public class FileMessageDto
{
    public Guid Id { get; set; }
    public string Nonce { get; set; }
    public string Tag { get; set; }
    public string Name { get; set; }
    public string Mime { get; set; }
    public long Size { get; set; }

    public static FileMessageDto MapFrom(FileMessage fileMessage)
    {
        return new FileMessageDto
        {
            Id = fileMessage.Id,
            Mime = fileMessage.Meta.Mime,
            Nonce = fileMessage.Nonce,
            Tag = fileMessage.Tag,
            Name = fileMessage.Meta.Name,
            Size = fileMessage.Meta.Size
        };
    }
}