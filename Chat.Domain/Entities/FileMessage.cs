using System.ComponentModel.DataAnnotations;
using Chat.Domain.ValueObjects;
using Shared.Abstractions;
using Shared.Extensions;
using Shared.Result;

namespace Chat.Domain.Entities;

public class FileMessage : Entity
{
    [Required(ErrorMessage = "Байти файлу не передані")]
    public string CipherText { get; set; }
    
    [Required(ErrorMessage = "Унікальний ключ має бути заповнений")]
    [Display(Name = "Ключ для унікальності шифрування")]
    public string Nonce { get; set; }
    
    [Required(ErrorMessage = "Ключ для цілісності відсутній")]
    [Display(Name = "Ключ для перевірки цілісності")]
    public string Tag { get; set; }
    
    [Required(ErrorMessage = "Meta файлу обов'язкове")]
    public FileMeta Meta { get; set; }

    //Navigation properties
    public Guid MessageId { get; set; }
    public Message Message { get; set; }
    
    //For EF
    public FileMessage() {}
    
    private FileMessage(Guid messageId, string cipherText, string nonce, string tag, FileMeta meta)
    {
        MessageId = messageId;
        CipherText = cipherText;
        Nonce = nonce;
        Tag = tag;
        Meta = meta;
    }

    public static Result<FileMessage> Create(Guid messageId, string cipherText, string nonce, string tag, FileMeta meta)
    {
        var fileMessage = new FileMessage(messageId, cipherText, nonce, tag, meta);
        var result = fileMessage.ValidateProperties();
        
        return result.IsSuccess ? Result<FileMessage>.Success(fileMessage) : result.MapTo<FileMessage>();
    }
}