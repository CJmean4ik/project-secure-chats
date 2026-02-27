using System.ComponentModel.DataAnnotations;
using System.Reflection;
using Shared.Constants;

namespace Chat.Domain.Validators;

[AttributeUsage(AttributeTargets.Class)]
public class FileMetaConsistenceAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var mimeProperty = validationContext.ObjectType.GetProperty("Mime");
        var extensionProperty = validationContext.ObjectType.GetProperty("Extension");

        if (mimeProperty == null || extensionProperty == null) return new ValidationResult("Поля Mime та Extension відсутні в сутності");

        var mimeValue = mimeProperty.GetValue(validationContext.ObjectInstance) as string;
        var extensionValue = extensionProperty.GetValue(validationContext.ObjectInstance) as string;

        if (string.IsNullOrEmpty(extensionValue) || string.IsNullOrEmpty(mimeValue)) return ValidationResult.Success;
        if (!MediaFileHelper.MediaTypes.TryGetValue(extensionValue, out var expectedMime)) return new ValidationResult("Цей формат файлу не підтримується.");
        if (!string.Equals(mimeValue, expectedMime, StringComparison.OrdinalIgnoreCase)) return new ValidationResult($"Невідповідність розширення {extensionValue} типу контенту {mimeValue}.");
        
        return ValidationResult.Success;
    }
}