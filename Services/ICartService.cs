using System.Collections.Generic;
using Web_shoe.Models;

namespace Web_shoe.Services
{
    public interface ICartService
    {
        void AddToCart(int productId, int quantity);
        void RemoveFromCart(int productId);
        void ClearCart();
        IList<CartItem> GetCartItems();
    }
}
