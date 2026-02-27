using Chat.API.Requests;
using FastEndpoints;
using FluentValidation;

namespace Chat.API.Validators;

public class GetChatListRequestValidator : Validator<GetChatListRequest>
{
    public GetChatListRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 30);
    }
}