using SmartShoppingCart;

class Program
{
    static ShoppingCart cart = new();
    static List<Product> catalog = BuildCatalog();

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            PrintMenu();

            Console.Write("Choose option: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1": ShowCatalog(); break;
                case "2": AddItem(); break;
                case "3": UpdateItem(); break;
                case "4": RemoveItem(); break;
                case "5": ViewCart(); break;
                case "6": ShowRecommendations(); break;
                case "0": return;
                default:
                    Console.WriteLine("Invalid option.");
                    Pause();
                    break;
            }
        }
    }

    static void PrintMenu()
    {
        Console.WriteLine("SMART SHOPPING CART");
        Console.WriteLine("--------------------------------");
        Console.WriteLine("1. View Product Catalog");
        Console.WriteLine("2. Add Item to Cart");
        Console.WriteLine("3. Update Item Quantity");
        Console.WriteLine("4. Remove Item");
        Console.WriteLine("5. View Cart");
        Console.WriteLine("6. View Recommendations");
        Console.WriteLine("0. Exit");
        Console.WriteLine("--------------------------------");
    }

    static void ShowCatalog()
    {
        Console.Clear();
        Console.WriteLine("PRODUCT CATALOG\n");

        foreach (var p in catalog)
            Console.WriteLine($"{p.Id}. {p.Name} - ${p.Price} ({p.Category})");

        Pause();
    }

    static void AddItem()
    {
        Console.WriteLine("");
        Console.WriteLine("ID\tProduct Name");
        foreach (var p in catalog)
            Console.WriteLine($"{p.Id}\t{p.Name}");

        Console.WriteLine("");
        Console.Write("Enter product ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) return;

        var product = catalog.FirstOrDefault(p => p.Id == id);
        if (product == null) return;

        Console.Write("Enter quantity: ");
        if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0) return;

        cart.AddItem(product, qty);
        Console.WriteLine("Item added to cart.");
        Pause();
    }

    static void UpdateItem()
    {
        if (!cart.Items.Any())
        {
            Console.WriteLine("Cart is empty.");
            Pause();
            return;
        }
        else
        {
            DisplayCartItems();
            Console.Write("Enter product ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) return;

            Console.Write("Enter new quantity (0 = remove): ");
            if (!int.TryParse(Console.ReadLine(), out int qty)) return;

            cart.UpdateQuantity(id, qty);
            Console.WriteLine("Cart updated.");
            Pause();
        }
    }

    static void RemoveItem()
    {
        if (!cart.Items.Any())
        {
            Console.WriteLine("Cart is empty.");
            Pause();
            return;
        }
        else
        {
            DisplayCartItems();
            Console.Write("Enter product ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) return;

            cart.RemoveItem(id);
            Console.WriteLine("Item removed.");
            Pause();
        }   
    }

    static void DisplayCartItems()
    {
        Console.WriteLine("YOUR CART");
        Console.WriteLine("--------------------------------");
        Console.WriteLine("ID\tProduct Name");
        foreach (var item in cart.Items)
            Console.WriteLine($"{item.Product.Id}\t{item.Product.Name} x{item.Quantity}");
    }
    static void ViewCart()
    {
        Console.Clear();
        var total = cart.GetTotal();

        Console.WriteLine("YOUR CART");
        Console.WriteLine("--------------------------------");

        if (!cart.Items.Any())
        {
            Console.WriteLine("Cart is empty.");
            Pause();
            return;
        }

        foreach (var item in cart.Items)
            Console.WriteLine($"{item.Product.Name} x{item.Quantity}  ${item.TotalPrice:F2}");

        Console.WriteLine("--------------------------------");
        Console.WriteLine($"Subtotal:  ${total.Subtotal:F2}");
        Console.WriteLine($"Discount: -${total.Discount:F2}");
        Console.WriteLine("--------------------------------");
        Console.WriteLine($"TOTAL:     ${total.Total:F2}");

        Pause();
    }

    static void ShowRecommendations()
    {
        Console.Clear();

        Console.WriteLine("YOU MIGHT ALSO LIKE...\n");

        var similar = cart.GetSimilarProducts(catalog);
        var bundles = cart.GetBundleSuggestions(catalog);

        Console.WriteLine("Similar Products:");
        foreach (var p in similar)
            Console.WriteLine($"- {p.Name} (${p.Price})");

        Console.WriteLine("\nBundle Suggestions:");
        foreach (var p in bundles)
            Console.WriteLine($"- {p.Name} (${p.Price})");

        Pause();
    }

    static void Pause()
    {
        Console.WriteLine("\nPress ENTER to continue...");
        Console.ReadLine();
    }

    static List<Product> BuildCatalog()
    {
        return new()
            {
                new Product(1, "Laptop", 999, "Electronics",
                    new[] { "computer", "work", "portable" }),

                new Product(2, "Wireless Mouse", 25, "Electronics",
                    new[] { "computer", "work", "wireless" }),

                new Product(3, "Mechanical Keyboard", 89, "Electronics",
                    new[] { "computer", "work", "gaming" }),

                new Product(4, "Headphones", 150, "Audio",
                    new[] { "music", "wireless", "portable" }),

                new Product(5, "Mouse", 25, "Electronics",
                    new[] { "computer", "work", "wireless" }),

                new Product(6, "Monitor", 300, "Electronics",
                    new[] { "computer" }),

                new Product(7, "Desk", 200, "Furniture",
                    new[] { "work", "office" })
        };

               

    }

}