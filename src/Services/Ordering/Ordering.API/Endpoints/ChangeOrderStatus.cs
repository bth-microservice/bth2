using Ordering.Application.Orders.Commands.ChangeOrderStatus;
using Ordering.Domain.Enums;

namespace Ordering.API.Endpoints;

public record ChangeOrderStatusRequest(string Status);
public record ChangeOrderStatusResponse(bool IsSuccess);

public class ChangeOrderStatus : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPatch("/orders/{id}/status", async (Guid id, ChangeOrderStatusRequest request, ISender sender) =>
        {
            if (!Enum.TryParse<OrderStatus>(request.Status, ignoreCase: true, out var status))
            {
                return Results.BadRequest(new { Message = $"Invalid order status: {request.Status}" });
            }

            var result = await sender.Send(new ChangeOrderStatusCommand(id, status));
            var response = result.Adapt<ChangeOrderStatusResponse>();

            return Results.Ok(response);
        })
        .WithName("ChangeOrderStatus")
        .Produces<ChangeOrderStatusResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .WithSummary("Change Order Status")
        .WithDescription("Change Order Status");
    }
}
