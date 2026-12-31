using FluentValidation;

namespace E_Commerce.Application.UseCases.Chat.SendStaffMessage;

public class SendStaffMessageCommandValidator : AbstractValidator<SendStaffMessageCommand>
{
    public SendStaffMessageCommandValidator()
    {
        RuleFor(x => x.ConversationId).NotEmpty();
        RuleFor(x => x.Content).NotEmpty().MaximumLength(2000);
    }
}
