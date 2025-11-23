using System.ComponentModel.DataAnnotations;
using System.Net;

namespace Identity.Domain.Validations;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class IpAddressAttribute : ValidationAttribute
{
    public IpAddressAttribute()
    {
        ErrorMessage = "IP Address некоректний";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null) return new ValidationResult(ErrorMessage);
        
        var ip = value.ToString();
        if(IPAddress.TryParse(ip, out _)) return ValidationResult.Success;
        
        return new ValidationResult(ErrorMessage);
    }
}