using System.ComponentModel.DataAnnotations;
using Chat.Domain.Validators;
using Shared.Abstractions;
using Shared.Constants;
using Shared.Errors;
using Shared.Extensions;
using Shared.Result;

namespace Chat.Domain.ValueObjects;

[FileMetaConsistence]
public class FileMeta : ValueObject
{
    [Required(ErrorMessage = "Ім'я файлу не вказане")]
    public string Name { get; set; }
    
    [Required(ErrorMessage = "Розмір файлу не вказаний")]
    [Range(1, 20971520, ErrorMessage = "Розмір файлу має бути від 1 байта до 20 МБ")]
    public long Size { get; set; }
    
    [Required(ErrorMessage = "Формат даних не вказаний")]
    public string Mime { get; set; }

    [Required(ErrorMessage = "Розширення файлу обов'язкове")]
    public string Extension { get; set; }
    
    protected override IEnumerable<object> GetEqualityComponents()
    {
       yield return Name;
       yield return Size;
       yield return Mime;
       yield return Extension;
    }

    public FileMeta(string name, long size, string mime, string extension)
    {
        Name = name;
        Size = size;
        Mime = mime;
        Extension = extension;
    }
    
    public static Result<FileMeta> Create(string name, long size, string mime, string extension)
    {
        var fileMeta = new FileMeta(name, size, mime, extension);
        var result = fileMeta.ValidateProperties();

        return result.IsSuccess ? Result<FileMeta>.Success(fileMeta) : result.MapTo<FileMeta>();
    }
}