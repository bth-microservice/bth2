using FluentValidation;
using Ordering.Domain.Enums;

namespace Ordering.Application.Orders.Commands.ChangeOrderStatus;

public record ChangeOrderStatusCommand(Guid OrderId, OrderStatus Status)
    : ICommand<ChangeOrderStatusResult>;

public record ChangeOrderStatusResult(bool IsSuccess);

public class ChangeOrderStatusCommandValidator : AbstractValidator<ChangeOrderStatusCommand>
{
    public ChangeOrderStatusCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty().WithMessage("OrderId is required");
        RuleFor(x => x.Status).IsInEnum().WithMessage("Status is invalid");
    }
}
