using System.ComponentModel.DataAnnotations;
using Shared.Abstractions;
using Shared.Extensions;
using Shared.Result;

namespace Identity.Domain.ValueObjects;

public class FullName : ValueObject
{
    [Required(ErrorMessage = "Ім'я обов'язкове")]
    [StringLength(50, MinimumLength = 4, ErrorMessage = "Ім'я повинно містити від 4 до 50 символів")]
    public string FirstName   { get; private set; }

    [StringLength(50, ErrorMessage = "По батькові не повинно перевищувати 50 символів")]
    public string? MiddleName { get; private set; }

    [Required(ErrorMessage = "Прізвище обов'язкове")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Прізвище повинно містити від 3 до 50 символів")]
    public string LastName   { get; private set; }

    public string Display => $"{LastName} {FirstName} {MiddleName}".TrimEnd();

    //For EF
    protected FullName() { }
    
    protected FullName(string firstName, string lastName, string? middleName = null)
    {
        FirstName = firstName;
        LastName = lastName;
        MiddleName = middleName;
    }

    public static Result<FullName> Create(string firstName, string lastName, string? middleName = null)
    {
        var fullName = new FullName(firstName, lastName, middleName);
        var validationResult = fullName.ValidateProperties();
        if (validationResult.IsFailure) return validationResult.MapTo<FullName>();
        return Result<FullName>.Success(fullName);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return FirstName;
        yield return LastName;
        if (MiddleName != null) yield return MiddleName;
    }
}