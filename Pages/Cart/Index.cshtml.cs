using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using Web_shoe.Data;
using Web_shoe.Models;
using Web_shoe.Services;

namespace Web_shoe.Pages.Cart
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly ICartService _cartService;

        public IndexModel(ApplicationDbContext context, ICartService cartService)
        {
            _context = context;
            _cartService = cartService;
        }

        public IList<(Product Product, int Quantity)> Items { get; set; }

        public void OnGet()
        {
            var cartItems = _cartService.GetCartItems();
            var productIds = cartItems.Select(ci => ci.ProductId).ToArray();
            var products = _context.Products.Where(p => productIds.Contains(p.Id)).ToDictionary(p => p.Id);

            Items = cartItems.Select(ci => (products[ci.ProductId], ci.Quantity)).ToList();
        }

        public IActionResult OnPostRemove(int productId)
        {
            _cartService.RemoveFromCart(productId);
            return RedirectToPage();
        }

        public IActionResult OnPostClear()
        {
            _cartService.ClearCart();
            return RedirectToPage();
        }
    }
}
