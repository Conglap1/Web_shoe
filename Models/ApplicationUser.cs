using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace Web_shoe.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public ICollection<Order> Orders { get; set; }
        public ICollection<Review> Reviews { get; set; }
        public ICollection<Address> Addresses { get; set; }
    }
}
