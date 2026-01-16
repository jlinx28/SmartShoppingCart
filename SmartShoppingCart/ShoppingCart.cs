using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShoppingCart
{
    public class ShoppingCart
    {
        public List<CartItem> Items { get; } = new();

        public void AddItem(Product product, int quantity)
        {
            if (product == null || quantity <= 0)
                return;

            var existing = Items.FirstOrDefault(i => i.Product.Id == product.Id);
            if (existing != null)
                existing.Quantity += quantity;
            else
                Items.Add(new CartItem(product, quantity));
        }

        public void RemoveItem(int productId)
        {
            Items.RemoveAll(i => i.Product.Id == productId);
        }

        public void UpdateQuantity(int productId, int quantity)
        {
            if (quantity <= 0)
            {
                RemoveItem(productId);
                return;
            }

            var item = Items.FirstOrDefault(i => i.Product.Id == productId);
            if (item != null)
                item.Quantity = quantity;
        }

        public DiscountResult GetTotal()
        {
            if (!Items.Any())
                return new DiscountResult();

            decimal subtotal = Items.Sum(i => i.TotalPrice);
            decimal bestDiscount = ApplyDiscounts(subtotal);

            return new DiscountResult
            {
                Subtotal = subtotal,
                Discount = bestDiscount
            };
        }

        private decimal ApplyDiscounts(decimal subtotal)
        {
            var discounts = new List<decimal>();

            discounts.Add(CalculateTotalDiscount(subtotal));
            discounts.Add(CalculateTotalDiscount(subtotal) + CalculateQuantityDiscount());
            discounts.Add(CalculateTotalDiscount(subtotal) + CalculateQuantityDiscount() + CalculateBundleDiscount(subtotal));

            return discounts.Max();
        }

        private decimal CalculateTotalDiscount(decimal subtotal)
        {
            return subtotal > 100 ? subtotal * 0.10m : 0;
        }

        private decimal CalculateQuantityDiscount()
        {
            return Items
                .Where(i => i.Quantity >= 3)
                .Sum(i => i.TotalPrice * 0.15m);
        }

        private decimal CalculateBundleDiscount(decimal subtotal)
        {
            var categories = Items
                .Select(i => i.Product.Category)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .GroupBy(c => c.Trim())
                .Count(g => g.Count() >= 3);

            return categories >= 1 ? subtotal * 0.05m : 0;
        }

        public List<Product> GetSimilarProducts(IEnumerable<Product> availableProducts)
        {
            if (!Items.Any() || availableProducts == null)
                return new List<Product>();

            var cartProductIds = Items.Select(i => i.Product.Id).ToHashSet();

            var cartTags = Items
                .SelectMany(i => i.Product.Tags ?? Enumerable.Empty<string>())
                .Select(t => t.Trim().ToLowerInvariant())
                .ToHashSet();

            return availableProducts
                .Where(p => !cartProductIds.Contains(p.Id)) // exclude cart items
                .Select(p => new
                {
                    Product = p,
                    MatchCount = (p.Tags ?? Enumerable.Empty<string>())
                        .Count(t => cartTags.Contains(t.Trim().ToLowerInvariant()))
                })
                .Where(x => x.MatchCount >= 1)
                .OrderByDescending(x => x.MatchCount)
                .ThenBy(x => x.Product.Price)
                .Take(5)
                .Select(x => x.Product)
                .ToList();
        }

        public List<Product> GetBundleSuggestions(IEnumerable<Product> availableProducts)
        {
 
            if (!Items.Any() || availableProducts == null)
                return new List<Product>();

            var cartProductIds = Items.Select(i => i.Product.Id).ToHashSet();

            var cartCategories = Items
                .Select(i => i.Product.Category)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Select(c => c.Trim().ToLowerInvariant())
                .ToHashSet();

            return availableProducts
                .Where(p => !cartProductIds.Contains(p.Id))
                .Where(p => !string.IsNullOrWhiteSpace(p.Category))
                .Where(p => !cartCategories.Contains(p.Category.Trim().ToLowerInvariant()))
                .OrderBy(p => p.Price)
                .Take(5)
                .ToList();

        }
    }
}
