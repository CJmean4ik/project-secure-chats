using Chat.API.Requests;
using FastEndpoints;
using FluentValidation;

namespace Chat.API.Validators;

public sealed class CreateMessageRequestValidator : Validator<CreateMessageRequest>
{
    public CreateMessageRequestValidator()
    {
        /*RuleFor(x => x.ChatId)
            .Custom((chatId, ctx) =>
            {
                if (chatId == Guid.Empty)
                    ctx.AddFailure("Ідентифікатор чату не може бути порожнім");
            });

        RuleFor(x => x.CipherText)
            .Custom((cipherText, ctx) =>
            {
                if (string.IsNullOrWhiteSpace(cipherText))
                    ctx.AddFailure("Зашифрований текст повідомлення обов'язковий");
            });

        RuleFor(x => x.Nonce)
            .Custom((nonce, ctx) =>
            {
                if (string.IsNullOrWhiteSpace(nonce))
                    ctx.AddFailure("Nonce обов'язковий");
            });

        RuleFor(x => x.Signature)
            .Custom((signature, ctx) =>
            {
                if (string.IsNullOrWhiteSpace(signature))
                    ctx.AddFailure("Підпис повідомлення обов'язковий");
            });*/
    }
}
