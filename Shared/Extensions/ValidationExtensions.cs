using System.ComponentModel.DataAnnotations;
using Shared.Errors;

namespace Shared.Extensions;

public static class ValidationExtensions
{
    public static Result.Result ValidateProperties(this object obj)
    {
        var validationResult = new List<ValidationResult>();
        var context = new ValidationContext(obj);
        var isValid = Validator.TryValidateObject(obj,context, validationResult, validateAllProperties: true);

        if (isValid) return Result.Result.Success();
        
        var error = ErrorBuilder.CreateValidation("Валідація не пройшла",$"Об'єкт {obj.GetType().Name} не пройшов валідацію. Дивіться деталі помилки");
        foreach (var validationError in validationResult)
        {
            var memberNames = validationError.MemberNames.Any() ? validationError.MemberNames : ["Unknown"];
            foreach (var memberName in memberNames)
            {
                error.AddField(memberName, validationError.ErrorMessage ?? "Помилка валідації");
            }
        }
        return Result.Result.Failure(error);
    }
}