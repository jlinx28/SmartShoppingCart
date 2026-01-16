using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShoppingCart
{
    public class Product
    {
        public int Id { get; }
        public string Name { get; }
        public decimal Price { get; }
        public string Category { get; }
        public HashSet<string> Tags { get; }

        public Product(int id, string name, decimal price, string category, IEnumerable<string> tags)
        {
            Id = id;
            Name = name;
            Price = price;
            Category = category ?? string.Empty;
            Tags = tags?.ToHashSet() ?? new HashSet<string>();
        }
    }
}
