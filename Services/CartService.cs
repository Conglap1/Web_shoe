using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Web_shoe.Models;

namespace Web_shoe.Services
{
    public class CartService : ICartService
    {
        private const string SessionKey = "Cart";
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CartService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ISession Session => _httpContextAccessor.HttpContext.Session;

        public IList<CartItem> GetCartItems()
        {
            var json = Session.GetString(SessionKey);
            if (string.IsNullOrEmpty(json)) return new List<CartItem>();
            return JsonSerializer.Deserialize<List<CartItem>>(json);
        }

        public void AddToCart(int productId, int quantity)
        {
            var items = GetCartItems().ToList();
            var existing = items.FirstOrDefault(i => i.ProductId == productId);
            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                items.Add(new CartItem { ProductId = productId, Quantity = quantity });
            }
            Session.SetString(SessionKey, JsonSerializer.Serialize(items));
        }

        public void RemoveFromCart(int productId)
        {
            var items = GetCartItems().ToList();
            items.RemoveAll(i => i.ProductId == productId);
            Session.SetString(SessionKey, JsonSerializer.Serialize(items));
        }

        public void ClearCart()
        {
            Session.Remove(SessionKey);
        }
    }
}
