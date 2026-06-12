using BuildingBlocks.Exceptions;
using Ordering.Domain.Exceptions;

namespace Ordering.Application.Orders.Commands.ChangeOrderStatus;

public class ChangeOrderStatusHandler(IApplicationDbContext dbContext)
    : ICommandHandler<ChangeOrderStatusCommand, ChangeOrderStatusResult>
{
    public async Task<ChangeOrderStatusResult> Handle(ChangeOrderStatusCommand command, CancellationToken cancellationToken)
    {
        var orderId = OrderId.Of(command.OrderId);
        var order = await dbContext.Orders
            .FindAsync([orderId], cancellationToken: cancellationToken);

        if (order is null)
        {
            throw new OrderNotFoundException(command.OrderId);
        }

        try
        {
            order.ChangeStatus(command.Status);
        }
        catch (DomainException exception)
        {
            throw new BadRequestException(exception.Message);
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return new ChangeOrderStatusResult(true);
    }
}
