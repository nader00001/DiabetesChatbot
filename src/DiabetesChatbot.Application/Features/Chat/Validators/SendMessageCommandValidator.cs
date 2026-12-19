using DiabetesChatbot.Application.Features.Chat.Commands;
using FluentValidation;

namespace DiabetesChatbot.Application.Features.Chat.Validators;

public sealed class SendMessageCommandValidator : AbstractValidator<SendMessageCommand>
{
    public const int MaxQuestionLength = 2000;

    public SendMessageCommandValidator()
    {
        RuleFor(x => x.PatientId).NotEmpty();
        RuleFor(x => x.Question)
            .NotEmpty().WithMessage("La question ne peut pas être vide.")
            .MaximumLength(MaxQuestionLength);
    }
}
