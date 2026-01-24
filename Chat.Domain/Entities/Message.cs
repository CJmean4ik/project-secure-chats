using System.ComponentModel.DataAnnotations;
using Chat.Domain.Specifications;
using Chat.Domain.ValueObjects;
using Shared.Abstractions;
using Shared.Extensions;
using Shared.Result;

namespace Chat.Domain.Entities;
//TODO: На будущее сделать, возможно, возможность прикреплять файлы
public class Message : Entity
{
    private readonly List<FileMessage> _attachments = new List<FileMessage>();
    
    [Required(ErrorMessage = "Відправник обов'язковий")] public Guid SenderId { get; set; }
    [Required(ErrorMessage = "Отримувач обов'язковий")] public Guid ReceiverId { get; set; }
    
    [Required(ErrorMessage = "Зашифроване повідомлення обов'язкове")]
    [Display(Name = "Зашифроване повідомлення")]
    public string CipherText { get; set; }
    
    [Required(ErrorMessage = "Унікальний ключ має бути заповнений")]
    [Display(Name = "Ключ для унікальності шифрування")]
    public string Nonce { get; set; }
    
    [Required(ErrorMessage = "Цифровий підпис обов'язковий")]
    [Display(Name = "Доводить авторство та цілісність повідомлення")]
    public string Signature { get; set; }

    //Navigations property
    public Guid ChatId { get; set; }
    public Aggregates.Chat Chat { get; set; }
    
    public IReadOnlyCollection<FileMessage> Attachments => _attachments;
    
    //For EF
    public Message()
    {
    }
    
    public static class Specs
    {
        public static Specification<Message> GetMessageByIdSpecification(Guid messageId) => new MessageByIdSpecification(messageId);
        public static Specification<Message> GetMyMessageSpecification(Guid senderId) => new MyMessageSpecification(senderId);
        
        public static Specification<Message> GetMessageByChatIdSpecification(Guid chatId) => new MessageByChatIdSpecification(chatId);
    }  
    
    private Message(Guid chatId, Guid senderId, Guid receiverId, string cipherText, string nonce, string signature)
    {
        SenderId = senderId;
        CipherText = cipherText;
        Nonce = nonce;
        Signature = signature;
        ReceiverId = receiverId;
        ChatId = chatId;
    }

    public static Result<Message> Create(Guid chatId, Guid senderId,Guid receiverId, string ciperText, string nonce, string signature)
    {
        var message = new Message(chatId, senderId, receiverId, ciperText, nonce, signature);

        var result = message.ValidateProperties();
        if (result.IsFailure)
        {
            return result.MapTo<Message>();
        }
        
        return Result<Message>.Success(message);
    }

    public Result<FileMessage> AttachFile(string nonce, string tag, FileMeta meta)
    {
        var file = FileMessage.Create(Id, nonce, tag, meta);
        if (file.IsFailure) return file;
        
        _attachments.Add(file.Value!);
        return file;
    }
}