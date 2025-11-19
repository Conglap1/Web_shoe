using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Web_shoe.Data;
using Web_shoe.Models;

namespace Web_shoe.Areas.Admin.Pages.Orders
{
    [Authorize(Roles = "Admin")]
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Order Order { get; set; }

        public async Task OnGetAsync(int id)
        {
            Order = await _context.Orders.Include(o => o.Items).ThenInclude(oi => oi.Product).FirstOrDefaultAsync(o => o.Id == id);
        }
    }
}
