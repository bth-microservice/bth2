namespace Shopping.Web.Pages
{
    public class ProductListModel
        (ICatalogService catalogService, IBasketService basketService, ILogger<ProductListModel> logger)
        : PageModel
    {
        public IEnumerable<string> CategoryList { get; set; } = [];
        public IEnumerable<ProductModel> ProductList { get; set; } = [];

        [BindProperty(SupportsGet = true)]
        public string SelectedCategory { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync(string categoryName, string searchTerm)
        {
            var response = await catalogService.GetProducts();
            var products = response.Products.ToList();

            CategoryList = products.SelectMany(p => p.Category).Distinct();
            ProductList = products;

            if (!string.IsNullOrWhiteSpace(categoryName))
            {
                ProductList = ProductList.Where(p => p.Category.Contains(categoryName));
                SelectedCategory = categoryName;
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                SearchTerm = searchTerm.Trim();
                ProductList = ProductList.Where(p =>
                    p.Name.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    p.Description.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    p.Category.Any(category => category.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase)));
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAddToCartAsync(Guid productId)
        {
            logger.LogInformation("Add to cart button clicked");
            var productResponse = await catalogService.GetProduct(productId);

            var basket = await basketService.LoadUserBasket();

            basket.Items.Add(new ShoppingCartItemModel
            {
                ProductId = productId,
                ProductName = productResponse.Product.Name,
                Price = productResponse.Product.Price,
                Quantity = 1,
                Color = "Black"
            });

            await basketService.StoreBasket(new StoreBasketRequest(basket));

            return RedirectToPage("Cart");
        }
    }
}
