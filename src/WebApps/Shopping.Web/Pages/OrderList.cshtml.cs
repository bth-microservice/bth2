namespace Shopping.Web.Pages
{
    public class OrderListModel
        (IOrderingService orderingService, ILogger<OrderListModel> logger)
        : PageModel
    {
        public IEnumerable<OrderModel> Orders { get; set; } = [];

        [TempData]
        public string? StatusMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            // assumption customerId is passed in from the UI authenticated user swn
            var customerId = new Guid("58c49479-ec65-4de2-86e7-033c546291aa");

            var response = await orderingService.GetOrdersByCustomer(customerId);
            Orders = response.Orders;

            return Page();
        }

        public async Task<IActionResult> OnPostChangeStatusAsync(Guid orderId, OrderStatus status)
        {
            logger.LogInformation("Change order status button clicked. OrderId: {OrderId}, Status: {Status}", orderId, status);

            try
            {
                await orderingService.ChangeOrderStatus(orderId, new ChangeOrderStatusRequest(status.ToString()));
                StatusMessage = $"Order status changed to {status}.";
            }
            catch (ApiException apiException)
            {
                ErrorMessage = string.IsNullOrWhiteSpace(apiException.Content)
                    ? apiException.Message
                    : apiException.Content;
            }

            return RedirectToPage();
        }
    }
}
