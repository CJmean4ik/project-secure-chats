using FluentValidation;

namespace Identity.Application.Commands.RegisterUser;

public class RegisterUserValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username обов'язковий")
            .MinimumLength(3).WithMessage("Username мінімум 3 символи")
            .MaximumLength(50).WithMessage("Username максимум 50 символів");
        
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email обов'язковий")
            .EmailAddress().WithMessage("Неправильний формат Email");
        
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Пароль обов'язковий")
            .MinimumLength(8).WithMessage("Пароль мінімум 8 символів")
            .Matches("[A-Z]").WithMessage("Пароль повинен містити велику літеру")
            .Matches("[a-z]").WithMessage("Пароль повинен містити малу літеру")
            .Matches("[0-9]").WithMessage("Пароль повинен містити цифру")
            .Matches("[^a-zA-Z0-9]").WithMessage("Пароль повинен містити спецсимвол");
        
        RuleFor(x => x.PublicKeyEncryption)
            .NotEmpty().WithMessage("PublicKeyEncryption обов'язковий");

        RuleFor(x => x.PublicKeySigning)
            .NotEmpty().WithMessage("PublicKeySigning обов'язковий");
        
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Ім'я обов'язкове")
            .MaximumLength(50).WithMessage("Ім'я занадто довге");

        RuleFor(x => x.MiddleName)
            .MaximumLength(50).WithMessage("По-батькові занадто довге");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Прізвище обов'язкове")
            .MaximumLength(50).WithMessage("Прізвище занадто довге");
    }
}