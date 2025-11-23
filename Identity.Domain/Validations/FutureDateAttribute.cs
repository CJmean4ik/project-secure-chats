using System.ComponentModel.DataAnnotations;

namespace Identity.Domain.Validations;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field , AllowMultiple = false)]
public class FutureDateAttribute : ValidationAttribute
{
    public FutureDateAttribute()
    {
        ErrorMessage = "Дата закінчення дії токена повинна бути в майбутньому";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if(value == null) return new ValidationResult(ErrorMessage);
        
        if (value is not DateTime expiredAt) return new ValidationResult(ErrorMessage);
        
        if (expiredAt < DateTime.UtcNow) return new ValidationResult(ErrorMessage);
        
        return ValidationResult.Success;
    }
}