using System.Xml;
using System.Xml.Linq;

namespace DigitalStoreLab2
{
    internal class Program
    {
        private static Customer currentCustomer = null;
        private static MongoCRUD loadedCustomers;

        static async Task Main(string[] args) 
        {
            //Textfile to save customers
            //string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\customers.txt");

            //List<Customer> loadedCustomers = CustomerFileHandler.LoadCustomers(filePath);

            var db = new MongoCRUD("DigitalShop");

            ///Products 
            var productList = new List<Product>
            {
                new Product ("Bread", 19.99, Category.Bakery),
                new Product ("Crossiant", 7.50, Category.Bakery),
                new Product ("Milk", 12.50, Category.Dairy),
                new Product ("Cheese", 49.99, Category.Dairy),
                new Product ("Apple", 4.99, Category.Fruit),
                new Product ("Yoghurt", 15.50, Category.Dairy),
                new Product ("Bacon", 40.00, Category.Meat),
                new Product ("Chicken", 69.99, Category.Meat),
                new Product ("Orange juice", 18.50, Category.Beverage),
                new Product ("Coffe", 39.00, Category.Beverage),
                new Product ("Ground beef", 59.99, Category.Meat),
                new Product ("Soda", 15.50, Category.Beverage),
                new Product ("Pear", 4.50, Category.Fruit),
                new Product ("Grapes", 29.99, Category.Fruit),
                new Product ("Canned beans", 15.50, Category.CannedGods),
                new Product ("Tomato soup", 18.00, Category.CannedGods),
                new Product ("Chips", 9.50, Category.Sweets),
                new Product ("Chocolate bar", 19.50, Category.Sweets),
            };

            // !!!! if database is empty, run this to add products !!!!

            //db.DeleteAllProducts("Products").Wait();

            //foreach (var product in productList)
            //{
            //    await db.AddProduct("Products", product);
            //}

            ShopManager shopManager = new ShopManager(productList, db);

            //Start loop
            bool isRunning = true;
            while (isRunning)
            {
                Console.Clear();
                DisplayStartMenu();
                string choice = Console.ReadLine();

                string name = "";
                string password = "";
                
                switch(choice)
                {
                    case "1":
                        //Register new customer
                        Console.Clear();
                        await shopManager.RegisterCustomer();

                        Console.WriteLine("Press any key to return back to menu...");
                        Console.ReadKey();
                        break;

                    case "2":
                        //Login
                        while (currentCustomer == null) 
                        {
                            Console.Clear();

                            currentCustomer = await shopManager.Login();
                        }
                        Thread.Sleep(1000);
                        break;

                    case "3":
                        Console.WriteLine("Exit");
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("Invaild selection");
                        Thread.Sleep(1000);
                        break;

                }

                //Store loop
                while (currentCustomer != null)
                {
                    Console.Clear();
                    DisplayStoreMenu();
                    string choice1 = Console.ReadLine();

                    switch (choice1)
                    {
                        case "1":
                            //Buy products menu
                            var displayedProducts = await shopManager.DisplayProducts(currentCustomer);

                            bool buyMenu = true;
                            while (buyMenu)
                            {
                                Console.Clear();
                                Console.WriteLine("0. Go back to menu.");
                                await shopManager.DisplayProducts(currentCustomer);

                                Console.Write("Enter product number: ");
                                int pNumber;
                                if (!int.TryParse(Console.ReadLine(), out pNumber))
                                {
                                    Console.WriteLine("Invalid input");
                                    Thread.Sleep(1000);
                                    continue;
                                }

                                if (pNumber == 0)
                                {
                                    buyMenu = false;
                                }
                                else if (pNumber > 0 && pNumber <= displayedProducts.Count)
                                {
                                    //Add product to cart
                                    Product selected = displayedProducts[pNumber - 1];
                                    await shopManager.AddToCart(currentCustomer, selected);
                                    Thread.Sleep(1000);
                                }
                                else
                                {
                                    Console.WriteLine("Invalid selection");
                                    Thread.Sleep(1000);
                                    continue;
                                }
                            }
                            break;

                        case "2":
                            // See cart
                           
                            bool seeCart = true;
                            while (seeCart)
                            {
                                Console.Clear();
                                shopManager.ShowCart(currentCustomer);

                                Console.WriteLine(new string('-', 50));
                                Console.WriteLine("[0] Return to menu");
                                Console.WriteLine("[1] Remove item");

                                int input;
                                if (!int.TryParse(Console.ReadLine(), out input))
                                {
                                    Console.WriteLine("Invalid input");
                                    Thread.Sleep(1000); 
                                    continue;
                                }

                                if (input == 0)
                                {
                                    break;
                                }
                                else if (input == 1)
                                {
                                    //Remove product from cart
                                    bool isRemove = true;
                                    while (isRemove)
                                    {
                                        Console.Clear();
                                        shopManager.ShowCart(currentCustomer);

                                        Console.WriteLine(new string('-', 50));
                                        Console.WriteLine("[0] Return to menu");
                                        Console.Write("Enter what product to remove: ");

                                        string selectedProduct = Console.ReadLine();

                                        if(selectedProduct == "0")
                                        {
                                            isRemove = false;
                                            seeCart = false;
                                            break;
                                        }

                                        bool removed = await shopManager.RemoveFromcart(currentCustomer, selectedProduct);
                                        if (removed)
                                        {
                                            Console.WriteLine("Product removed");
                                            Thread.Sleep(1000);
                                            isRemove = false;
                                        }
                                        else
                                        {
                                            Console.WriteLine("No product found");
                                            Thread.Sleep(1000);
                                            continue;
                                        }
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Invalid input");
                                    Thread.Sleep(1000);
                                }
                            }
                            break;

                        case "3":
                            //Checkout
                            bool bill = true;
                            while (bill)
                            {
                                Console.Clear();
                                shopManager.ShowCart(currentCustomer);

                                Console.WriteLine(new string('-', 50));
                                Console.WriteLine("[0] Return to menu");
                                Console.WriteLine("[1] Buy products");

                                int buyInput;
                                if (!int.TryParse(Console.ReadLine(), out buyInput))
                                {
                                    Console.WriteLine("Invalid input");
                                    Thread.Sleep(1000);
                                    continue;
                                }

                                if (buyInput == 0)
                                {
                                    break;
                                }
                                else if (buyInput == 1)
                                {
                                    Console.Clear();
                                    shopManager.CheckoutBill(currentCustomer);
                                    currentCustomer.Cart.Clear();
                                    await db.UpdateCustomer("Customers", currentCustomer.Id, currentCustomer);
                                    Console.WriteLine("Press any key to return to menu...");
                                    Console.ReadKey();
                                    break;
                                }
                                else
                                {
                                    Console.WriteLine("Invalid input");
                                }
                            }
                            break;

                        case "4":
                            //User profile and settings
                            bool changeCurrency = true;
                            while(changeCurrency)
                            {
                                Console.Clear();
                                Console.WriteLine("--Customer Profile--");
                                Console.WriteLine(currentCustomer);
                                Console.WriteLine(new string('-', 50));
                                Console.WriteLine("[0] Return to menu");
                                Console.WriteLine("[1] Change currency");

                                int input;
                                if(!int.TryParse(Console.ReadLine(), out input)) 
                                {
                                    Console.WriteLine("Invalid input");
                                    Thread.Sleep(1000);
                                    continue;
                                }

                                if(input == 0)
                                {
                                    break;
                                }
                                else if(input == 1)
                                {
                                   
                                    bool currencyMenu = true;
                                    while(currencyMenu)
                                    {
                                        Console.Clear();
                                        Console.WriteLine("Choose preferred currency:");
                                        Console.WriteLine("[1] SEK");
                                        Console.WriteLine("[2] EUR");
                                        Console.WriteLine("[3] USD");

                                        int inputCurrency;
                                        if(!int.TryParse(Console.ReadLine(), out inputCurrency))
                                        {
                                            Console.WriteLine("Invalid input");
                                            Thread.Sleep(1000);
                                            continue;
                                        }

                                        if (inputCurrency == 1)
                                        {
                                            currentCustomer.SetCurrency(Currency.SEK);
                                            break;
                                        }
                                        else if (inputCurrency == 2)
                                        {
                                            currentCustomer.SetCurrency(Currency.EUR);
                                            break;
                                        }
                                        else if (inputCurrency == 3)
                                        {
                                            currentCustomer.SetCurrency(Currency.USD);
                                            break;
                                        }
                                        else
                                        {
                                            Console.WriteLine("Invalid input");
                                        }
                                    }

                                    Console.WriteLine("Currency changed");
                                    Thread.Sleep(1000);
                                    break;
                                }
                                else
                                {
                                    Console.WriteLine("Invalid input");
                                }
                            }
                            break;
                        case "5":
                            //Log out
                            currentCustomer = null;
                            break;
                        case "6":
                             //Admin panel
                             bool adminMenu = true;
                            while (adminMenu)
                            {
                                Console.Clear();
                                DisplayAdminMenu();

                                int input;
                                if (!int.TryParse(Console.ReadLine(), out input))
                                {
                                    Console.WriteLine("Invalid input");
                                    Thread.Sleep(1000);
                                    continue;
                                }
                                if(input == 0)
                                {
                                    break;
                                }
                                else
                                {
                                    switch (input)
                                    {
                                        case 1:
                                            //View all products
                                            Console.Clear();
                                            var allProducts = await db.GetAllProducts("Products");

                                            Console.WriteLine("-- All products --");

                                            foreach (var product in allProducts)
                                            {
                                                Console.WriteLine($"{product.Name} | Price: {product.Price} SEK | Category: {product.Category} | ID: {product.Id}");
                                            }
                                            Console.WriteLine("Press any key to return...");
                                            Console.ReadKey();
                                            break;

                                        case 2:
                                            //Add product
                                            Console.Clear();
                                            Console.WriteLine("-- Add new product --");
                                            Console.Write("Enter product name: ");
                                            string productName = Console.ReadLine();
                                            Console.Write("Enter product price (SEK): ");
                                            double productPrice;

                                            if (!double.TryParse(Console.ReadLine(), out productPrice))
                                            {
                                                Console.WriteLine("Invalid price input");
                                                Thread.Sleep(1000);
                                                break;
                                            }

                                            Console.WriteLine("Select product category:");
                                            foreach (var category in Enum.GetValues(typeof(Category)))
                                            {
                                                Console.WriteLine($"[{(int)category}] {category}");
                                            }

                                            int categoryInput;
                                            if (!int.TryParse(Console.ReadLine(), out categoryInput) || !Enum.IsDefined(typeof(Category), categoryInput))
                                            {
                                                Console.WriteLine("Invalid category input");
                                                Thread.Sleep(1000);
                                                break;
                                            }

                                            Category productCategory = (Category)categoryInput;
                                            Product newProduct = new Product(productName, productPrice, productCategory);
                                            await db.AddProduct("Products", newProduct);
                                            Console.WriteLine("Product added");
                                            Thread.Sleep(1000);
                                            break;

                                        case 3:
                                            //Remove product
                                            Console.Clear();
                                            Console.WriteLine("-- Remove product --");
                                            Console.Write("Enter product ID to remove: ");
                                            string productId = Console.ReadLine();
                                            string result = await db.DeleteProduct("Products", productId);
                                            Console.WriteLine(result);
                                            Thread.Sleep(1000);
                                            break;

                                        default:
                                            Console.WriteLine("Invalid selection");
                                            Thread.Sleep(1000);
                                            break;
                                    }
                                }
                            }
                            break;
                        default:
                            Console.WriteLine("Invalid selection");
                            Thread.Sleep(1000);
                            break;
                        
                    }
                }
            }
        }

        public static void DisplayStartMenu()
        {
            Console.WriteLine("-- Shop --");
            Console.WriteLine("[1] Register new customer");
            Console.WriteLine("[2] Login");
            Console.WriteLine("[3] Exit");
        }

        public static void DisplayStoreMenu()
        {
            Console.WriteLine("-- Shop menu --");
            Console.WriteLine("[1] Products");
            Console.WriteLine("[2] Cart");
            Console.WriteLine("[3] Checkout");
            Console.WriteLine("[4] User profile");
            Console.WriteLine("[5] Log out");
            Console.WriteLine("[6] Admin panel");
        }

        public static void DisplayAdminMenu()
        {
            Console.WriteLine("-- Admin panel --");
            Console.WriteLine("[0] Exit admin panel");
            Console.WriteLine("[1] View all products");
            Console.WriteLine("[2] Add product");
            Console.WriteLine("[3] Remove product");
        }

        public static bool IsExit(string input)
        {
            if (input.ToLower() == "exit")
            {
                return true;
            } 
            else
            {
                return false;
            }
        }
    }
}
