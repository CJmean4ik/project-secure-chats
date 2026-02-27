using Chat.API.Requests;
using FastEndpoints;
using FluentValidation;

namespace Chat.API.Validators;

public class GetMessageRequestValidator : Validator<GetMessageRequest>
{
    public GetMessageRequestValidator()
    {
        RuleFor(x => x.ChatId)
            .Custom((chatId, ctx) =>
            {
                if (chatId == Guid.Empty)
                    ctx.AddFailure("Ідентифікатор чату не може бути порожнім");
            });

        RuleFor(x => x.Page)
            .Custom((page, ctx) =>
            {
                if (page <= 0)
                    ctx.AddFailure("Номер сторінки має бути більшим за 0");
            });

        RuleFor(x => x.PageSize)
            .Custom((pageSize, ctx) =>
            {
                if (pageSize <= 0)
                    ctx.AddFailure("Розмір сторінки має бути більшим за 0");

                if (pageSize > 100)
                    ctx.AddFailure("Розмір сторінки не може перевищувати 100");
            });
    }
}