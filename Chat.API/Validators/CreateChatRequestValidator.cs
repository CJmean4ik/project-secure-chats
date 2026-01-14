using Chat.API.Requests;
using FastEndpoints;
using FluentValidation;

namespace Chat.API.Validators;

public sealed class CreateChatRequestValidator : Validator<CreateChatRequest>
{
    public CreateChatRequestValidator()
    {
        RuleFor(x => x.RecipientId)
            .Custom((recipientId, ctx) =>
            {
                if (recipientId == Guid.Empty)
                    ctx.AddFailure("Ідентифікатор отримувача не може бути порожнім");

                if (Guid.TryParse(recipientId.ToString(), out _) == false) ctx.AddFailure("Некоректний формат ідентифікатор. Очікується формат GUID");
            });

        RuleFor(x => x.RecipientName)
            .Custom((name, ctx) =>
            {
                if (string.IsNullOrWhiteSpace(name))
                    ctx.AddFailure("Ім'я отримувача обов'язкове");
                if (name.Length > 100)
                    ctx.AddFailure("Ім'я отримувача не може бути довшим за 100 символів");
            });

        RuleFor(x => x.CreatorName)
            .Custom((name, ctx) =>
            {
                if (string.IsNullOrWhiteSpace(name))
                    ctx.AddFailure("Ім'я відправника обов'язкове");
                if (name.Length > 100)
                    ctx.AddFailure("Ім'я відправника не може бути довшим за 100 символів");
            });
        
    }
}