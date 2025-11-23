using System.ComponentModel.DataAnnotations;
using Shared.Abstractions;
using Shared.Extensions;
using Shared.Result;

namespace Identity.Domain.ValueObjects;
public class Email : ValueObject
{
    [EmailAddress]
    [Required]
    public string Mail { get; private set; }
    
    protected Email(string value) => Mail = value;

    public static Result<Email> Create(string value)
    {
        var email = new Email(value);
        var result = email.ValidateProperties();
        return result.IsFailure ? result.MapTo<Email>() : Result<Email>.Success(email);
    }
    
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Mail;
    }
}