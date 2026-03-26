using AdvanceC_2.DTOs;

namespace AdvanceC_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> catalog = new()
            {
                new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
                new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
                new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
                new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
                new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
                new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
                new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
                new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
                new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 60 },
                new Product { Id = 10, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 15 }
            };



            // ==========================================
            // Task 01: Smart Product Search
            // ==========================================
            Console.WriteLine("Task 01: Smart Product Search");
            Console.WriteLine("--- Electronics---");
            var electronics = SearchProducts(catalog, p => p.Category == "Electronics");
            electronics.ForEach(p => Console.WriteLine($" - {p.Name} ({p.Category})"));

            Console.WriteLine("\n--- Under $50 ---");
            var cheapProducts = SearchProducts(catalog, p => p.Price < 50);
            cheapProducts.ForEach(p => Console.WriteLine($" - {p.Name} (${p.Price})"));

            Console.WriteLine("\n--- Products that are in stock (Stock > 0) ---");
            var inStock = SearchProducts(catalog, p => p.Stock > 0);
            inStock.ForEach(p => Console.WriteLine($" - {p.Name} (Stock: {p.Stock})"));

            Console.WriteLine("\n--- Clothing products under $100 ---");
            var cheapClothing = SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100);
            cheapClothing.ForEach(p => Console.WriteLine($" - {p.Name} (${p.Price}, {p.Category})"));

            Console.WriteLine("\n==========================================");

            // ==========================================
            // Task 02: Custom Report Generator
            // ==========================================
            Console.WriteLine("--- TASK 02: CUSTOM REPORT GENERATOR ---");

            // 3.1 Print Reports
            Console.WriteLine("\n[Scenario 1] Short Report:");
            PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));

            Console.WriteLine("\n[Scenario 2] Detailed Report:");
            PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));

            // 3.2 Transform Products
            Console.WriteLine("\n[Scenario 3] Summary List:");
            var summaries = TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
            summaries.ForEach(s => Console.WriteLine(s));

            Console.WriteLine("\n[Scenario 4] Price Label:");
            var labels = TransformProducts(catalog, p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");
            labels.ForEach(l => Console.WriteLine(l));

            // 3.3 Filter Products
            Console.WriteLine("\n[Scenario 5] Low-Stock Alert:");
            var lowStockProducts = FilterProducts(catalog, p => p.Stock > 0 && p.Stock < 20);
            foreach (var p in lowStockProducts)
            {
                Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
            }

            Console.ReadLine();

            #region  Method Implementations
            // TASK 01
            // Delegate Used: Func<Product, bool>
            // Why: Func is used when we want to pass in a method that takes parameters and returns a value. 
            // Here, it takes a Product and returns a boolean (true if it matches the search criteria, false otherwise).
            static List<Product> SearchProducts(List<Product> products, Func<Product, bool> condition)
            {
                List<Product> result = new List<Product>();
                foreach (var p in products)
                {
                    if (condition(p))
                    {
                        result.Add(p);
                    }
                }
                return result;
            }


            // TASK 03.1
            // Delegate Used: Action<Product>
            // Why: Action is used for methods that take parameters but return void (no return value).
            // It's perfect for printing because printing does not produce a new data value to return.
            static void PrintReport(List<Product> products, Action<Product> printAction)
            {
                foreach (var p in products)
                {
                    printAction(p);
                }
            }


            // TASK 03.2
            // Delegate Used: Func<Product, string>
            // Why: We need to transform an object of type Product into a completely different type (string).
            // Func<Product, string> takes a Product and outputs a string representing the transformed data.
            static List<string> TransformProducts(List<Product> products, Func<Product, string> transformFunc)
            {
                List<string> result = new List<string>();
                foreach (var p in products)
                {
                    result.Add(transformFunc(p));
                }
                return result;
            }


            // TASK 03.3
            // Delegate Used: Predicate<Product>
            // Why: Predicate is a specialized delegate built specifically for checking if an object meets a certain criteria.
            // It acts exactly like Func<Product, bool> but communicates the intent ("checking a condition") more clearly.
            static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
            {
                List<Product> result = new List<Product>();
                foreach (var p in products)
                {
                    if (condition(p))
                    {
                        result.Add(p);
                    }
                }
                return result;
            }

            #endregion
        }
    }
}


