using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalStoreLab2
{
    public class ShopManager
    {


        private readonly MongoCRUD _db;
        private const string CustomersTable = "Customers";
        private const string ProductsTable = "Products";

        public ShopManager(List<Product> productList, MongoCRUD db)
        {
            _db = db;
        }



        // Customers

        // Create
        public async Task<Customer> RegisterCustomer()
        {

            MongoCRUD service = new MongoCRUD("Customers");

            Console.WriteLine("Register new user");
            Console.Write("Enter username: ");
            string name = Console.ReadLine();
            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            var existing = await _db.GetCustomerByName(CustomersTable, name);
            if (existing != null)
            {
                Console.WriteLine("Username already exist");
                return null;
            }

            var newCustomer = new Customer(name, password);

            await _db.AddCustomer(CustomersTable, newCustomer);

            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine($"{name} registered sucessfully!");
            Console.ResetColor();
            return newCustomer;
        }

        // Login
        public async Task<Customer> Login()
        {
            Console.Write("Enter username: ");
            string name = Console.ReadLine();
            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            var found = await _db.GetCustomerByName(CustomersTable, name);
            if (found == null)
            {
                bool tryAgain = true;
                while (tryAgain)
                {
                    Console.Clear();
                    Console.WriteLine("User does not exist. Want to register new customer? (y/n)");
                    string input = Console.ReadLine().ToLower();
                    if (input == "y")
                    {
                        Console.Clear();
                        return await RegisterCustomer();
                        
                    }
                    else if (input != "n")
                    {
                        Console.WriteLine("Invalid input");
                        Thread.Sleep(1000);
                        continue;
                    }
                    else
                    {
                        return null;
                    }
                }
            }
            if (!found.VerifyPassword(password))
            {
                Console.WriteLine("Wrong password. Try again...");
                Thread.Sleep(1000);
                return null;
            }
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine($"Welcome {name}");
            Console.ResetColor();
            return found;
        }


        // Display
        public async Task<List<Product>> DisplayProducts(Customer c)
        {
            var products = await _db.GetAllProducts(ProductsTable);

            var groupedByCategory = products.GroupBy(p => p.Category);

            List<Product> orderOfProducts = new();
            int displayIndex = 1;

            foreach (var categoryGroup in groupedByCategory)
            {
                Console.WriteLine($"--{categoryGroup.Key}--");

                foreach (var product in categoryGroup)
                {
                    Console.WriteLine($"{displayIndex}. {"",-1}{product.Name,-25} {ConvertCurrency(product.Price, c.PreferredCurrency)}{CurrencySurfix(c.PreferredCurrency),3}");
                    orderOfProducts.Add(product);
                    displayIndex++;
                }
            }

            return orderOfProducts;
        }
        public async Task AddToCart(Customer c, Product product)
        {
            if (c.Cart == null)
            {
                c.Cart = new List<CartItem>();
            }

            var existingCartItem = c.Cart.FirstOrDefault(ci => ci.Product.Name == product.Name);

            if (existingCartItem != null)
            {
                existingCartItem.IncreaseQuantity();
                Console.WriteLine($"{product.Name} added to cart");
            }
            else
            {
                c.Cart.Add(new CartItem(product));
                Console.WriteLine($"{product.Name} added to cart");
            }

            await _db.UpdateCustomer(CustomersTable, c.Id, c);
        }

        // Remove from cart
        public async Task<bool> RemoveFromcart(Customer c, string selectedProduct)
        {
            if (c.Cart == null || c.Cart.Count == 0)
                return false;

            selectedProduct = selectedProduct.Trim().ToLower();
            for (int i = 0; i < c.Cart.Count; i++)
            {
                if (selectedProduct.ToLower() == c.Cart[i].Product.Name.ToLower())
                {
                    if (c.Cart[i].Quantity > 1)
                    {
                        c.Cart[i].DecreaseQuantity();
                    }
                    else
                    {
                        c.Cart.RemoveAt(i);
                    }

                    await _db.UpdateCustomer(CustomersTable, c.Id, c);
                    return true;
                }
            }
            return false;
        }




        // old

        //public void RegisterCustomer()
        //{
        //    Console.WriteLine("Register new user");

        //    Console.Write("Enter username: ");
        //    string name = Console.ReadLine();

        //    Console.Write("Enter password: ");
        //    string password = Console.ReadLine();

        //    if (customerList.Any(c => c.Name == name))
        //    {
        //        Console.WriteLine("Username already exist");
        //    }
        //    else
        //    {
        //        customerList.Add(new Customer(name, password));
        //        Console.ForegroundColor = ConsoleColor.DarkGreen;
        //        Console.WriteLine($"{name} registered sucessfully!");
        //        Console.ResetColor();
        //    }
        //} 

        //public Customer Login(string name, string password)
        //{
        //    var found = customerList.FirstOrDefault(c => c.Name == name);
        //    if (found == null)
        //    {
        //        bool tryAgain = true;
        //        while(tryAgain)
        //        {
        //            Console.Clear();
        //            Console.WriteLine("User does not exist. Want to register new customer? (y/n)");
        //            string input = Console.ReadLine().ToLower();
        //            if (input == "y")
        //            {
        //                Console.Clear();
        //                RegisterCustomer();
        //                Thread.Sleep(1000);
        //                return null;
        //            }
        //            else if (input != "n")
        //            {
        //                Console.WriteLine("Invalid input");
        //                Thread.Sleep(1000);
        //                continue;
        //            }
        //            else
        //            {
        //                return null;
        //            }
        //        }
        //    }
        //    if (!found.VerifyPassword(password))
        //    {
        //        Console.WriteLine("Wrong password. Try again...");
        //        Thread.Sleep(1000);
        //        return null;
        //    }
        //    Console.ForegroundColor= ConsoleColor.DarkGreen;
        //    Console.WriteLine($"Welcome {name}");
        //    Console.ResetColor();
        //    Customer currentCustomer = found;
        //    return currentCustomer;
        //} 

        //public List<Product> DisplayProducts(Customer c) 
        //{
        //    //Sort by category
        //    var groupedByCategory = productList.GroupBy(p => p.Category);

        //    List<Product> orderOfProducts = new List<Product>();
        //    int displayIndex = 1;

        //    foreach (var categoryGroup in groupedByCategory) 
        //    {
        //        Console.WriteLine($"--{categoryGroup.Key}--");

        //        foreach(var product in categoryGroup)
        //        {
        //            Console.WriteLine($"{displayIndex}. {"",-1}{product.Name,-25} {ConvertCurrency(product.Price, c.PreferredCurrency)}{CurrencySurfix(c.PreferredCurrency),3}");
        //            orderOfProducts.Add(product);
        //            displayIndex++;
        //        }
        //    }
        //    return orderOfProducts;
        //}

        //public void AddToCart(Customer c, Product product)
        //{
        //    if (c.Cart != null)
        //    {

        //        foreach (var cartItem in c.Cart)
        //        {
        //            if (cartItem.Product == product)
        //            {
        //                cartItem.IncreaseQuantity();
        //                Console.WriteLine($"{product} added to cart");
        //                return;
        //            }
        //        }
        //    }
        //    else
        //    {
        //        c.Cart = new List<CartItem>();
        //        c.Cart.Add(new CartItem(product));
        //        Console.WriteLine($"{product} added to cart");
        //    }
        //}

        //public bool RemoveFromcart(Customer c, string selectedProduct)
        //{
        //    for (int i = 0; i < c.Cart.Count; i++)
        //    {
        //        if (selectedProduct.ToLower() == c.Cart[i].Product.Name.ToLower())
        //        {
        //            if (c.Cart[i].Quantity > 1)
        //            {
        //                c.Cart[i].DecreaseQuantity();
        //            }
        //            else
        //            {
        //                c.Cart.Remove(c.Cart[i]);
        //            }
        //            return true;
        //        }
        //    }
        //    return false;
        //}

        public void ShowCart(Customer c)
        {
            foreach (var cartItem in c.Cart)
            {
                Console.WriteLine(cartItem.ToString(c.PreferredCurrency) + CurrencySurfix(c.PreferredCurrency));
            }
            Console.WriteLine(new string('-', 50));
            Console.WriteLine($"Products: {c.Cart.Count}");
            Console.WriteLine($"Total: {GetTotal(c)}{CurrencySurfix(c.PreferredCurrency)}");
        }

        public void CheckoutBill(Customer c)
        {
            Console.WriteLine(new string('-', 50));

            foreach (var cartItem in c.Cart)
            {
                Console.WriteLine(cartItem.ToString(c.PreferredCurrency) + CurrencySurfix(c.PreferredCurrency));
            }

            double discountProcentage = Math.Round((1 - c.Discount()) * 100, 0);

            Console.WriteLine($"\nProducts: {c.Cart.Count}");
            Console.WriteLine(new string('-', 50));
            Console.WriteLine("DISCOUNT");
            Console.WriteLine($"{c.Type(),-25} {discountProcentage + "%",-10} {"-" + GetDiscountedAmount(c),10}");
            Console.WriteLine(new string('-', 50));

            double grandTotal = GetTotal(c) * c.Discount();

            Console.WriteLine($"TOTAL: {Math.Round(grandTotal, 2)}");
        }

        public double GetTotal(Customer c)
        {
            double total = 0;
            for (int i = 0; i < c.Cart.Count; i++)
            {
                total += c.Cart[i].GetTotalPrice();
            }
            double convertedTotal = ConvertCurrency(total, c.PreferredCurrency);

            return Math.Round(convertedTotal, 2);
        }

        public double GetDiscountedAmount(Customer c)
        {
            double sum = GetTotal(c) * c.Discount();
            double discountedSum = GetTotal(c) - sum;
            return Math.Round(discountedSum, 2);
        }

        public static double ConvertCurrency(double AmountSek, Currency targetCurrency)
        {
            if (targetCurrency == Currency.EUR)
            {
                return Math.Round(AmountSek * 0.088, 2);
            }
            else if (targetCurrency == Currency.USD)
            {
                return Math.Round(AmountSek * 0.095, 2);
            }
            else
            {
                return AmountSek;
            }
        }

        public string CurrencySurfix(Currency c)
        {
            if (c == Currency.USD)
            {
                return "$";
            }
            else if (c == Currency.EUR)
            {
                return "£";
            }
            else if (c == Currency.SEK)
            {
                return "kr";
            }
            else
            {
                return "kr";
            }
        }

    }
}
