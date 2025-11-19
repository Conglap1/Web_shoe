using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Web_shoe.Data;
using Web_shoe.Models;
using Web_shoe.Services;

namespace Web_shoe.Pages.Products
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly ICartService _cartService;

        public DetailsModel(ApplicationDbContext context, ICartService cartService)
        {
            _context = context;
            _cartService = cartService;
        }

        public Product Product { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Product = await _context.Products
                .Include(p => p.Images)
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (Product == null) return NotFound();

            return Page();
        }

        public IActionResult OnPostAddToCart(int id, int qty = 1)
        {
            _cartService.AddToCart(id, qty);
            return RedirectToPage("Index");
        }
    }
}
