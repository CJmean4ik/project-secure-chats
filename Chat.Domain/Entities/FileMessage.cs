using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Chat.Domain.Specifications;
using Chat.Domain.ValueObjects;
using Shared.Abstractions;
using Shared.Extensions;
using Shared.Result;

namespace Chat.Domain.Entities;

public class FileMessage : Entity
{
    [NotMapped] private byte[] _tempBytes;
    
    [Required(ErrorMessage = "Унікальний ключ має бути заповнений")]
    [Display(Name = "Ключ для унікальності шифрування")]
    public string Nonce { get; set; }
    
    [Required(ErrorMessage = "Ключ для цілісності відсутній")]
    [Display(Name = "Ключ для перевірки цілісності")]
    public string Tag { get; set; }
    
    [Required(ErrorMessage = "Meta файлу обов'язкове")]
    public FileMeta Meta { get; set; }
    
    public string RelativePath { get; set; }

    //Navigation properties
    public Guid MessageId { get; set; }
    public Message Message { get; set; }
    
    //For EF
    public FileMessage() {}

    public class Spec
    {
        public static Specification<FileMessage> GetFileByIdSpecification(Guid id) => new FileByIdSpecification(id);
    }
    
    private FileMessage(Guid messageId, string nonce, string tag, FileMeta meta)
    {
        MessageId = messageId;
        Nonce = nonce;
        Tag = tag;
        Meta = meta;
    }

    public static Result<FileMessage> Create(Guid messageId, string nonce, string tag, FileMeta meta)
    {
        var fileMessage = new FileMessage(messageId, nonce, tag, meta);
        var result = fileMessage.ValidateProperties();
        
        return result.IsSuccess ? Result<FileMessage>.Success(fileMessage) : result.MapTo<FileMessage>();
    }
    
    public void BindRelativePath(string relativePath)
    {
        RelativePath = relativePath;
    }
    
    public void BindTempBytes(byte[] tempBytes)
    {
        _tempBytes =  tempBytes;
    }

    public byte[] FlushBytes()
    {
        var copy = new byte[_tempBytes.Length];
        Buffer.BlockCopy(_tempBytes, 0, copy, 0, _tempBytes.Length);
        Array.Clear(_tempBytes, 0, _tempBytes.Length);
        return copy;
    }
}