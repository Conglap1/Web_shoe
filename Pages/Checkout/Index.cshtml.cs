using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Linq;
using System.Threading.Tasks;
using Web_shoe.Data;
using Web_shoe.Models;
using Web_shoe.Services;

namespace Web_shoe.Pages.Checkout
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly ICartService _cartService;

        public IndexModel(ApplicationDbContext context, ICartService cartService)
        {
            _context = context;
            _cartService = cartService;
        }

        public System.Collections.Generic.List<(Product Product, int Quantity)> Items { get; set; }

        public void OnGet()
        {
            var cartItems = _cartService.GetCartItems();
            var ids = cartItems.Select(ci => ci.ProductId).ToArray();
            var products = _context.Products.Where(p => ids.Contains(p.Id)).ToDictionary(p => p.Id);
            Items = cartItems.Select(ci => (products[ci.ProductId], ci.Quantity)).ToList();
        }

        public async Task<IActionResult> OnPostAsync(string shippingLine1, string shippingCity, string shippingPostalCode)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value;
            var cartItems = _cartService.GetCartItems();
            if (!cartItems.Any()) return RedirectToPage("/Cart/Index");

            var order = new Order
            {
                ApplicationUserId = userId,
                OrderDate = System.DateTime.UtcNow,
                Total = 0
            };
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            decimal total = 0;
            foreach (var ci in cartItems)
            {
                var product = await _context.Products.FindAsync(ci.ProductId);
                if (product == null) continue;
                var unitPrice = product.Price;
                var oi = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = product.Id,
                    Quantity = ci.Quantity,
                    UnitPrice = unitPrice
                };
                _context.OrderItems.Add(oi);
                total += unitPrice * ci.Quantity;
            }

            order.Total = total;
            _context.Addresses.Add(new Models.Address { ApplicationUserId = userId, Line1 = shippingLine1, City = shippingCity, PostalCode = shippingPostalCode, Country = "" });
            await _context.SaveChangesAsync();

            _cartService.ClearCart();
            return RedirectToPage("/Checkout/Success", new { id = order.Id });
        }
    }
}
