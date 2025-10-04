using System.Xml.Linq;

namespace DigitalStoreLab2
{
    internal class Program
    {
        private static Customer currentCustomer = null;
        static void Main(string[] args)  // LÄGG TILL CONSOLE.CLEAR(); OCH TIME.SLEEP ELLER READKEY();
        {
            ShopManager shopManager = new ShopManager();

            var productList = new List<Product>
            {
                
            };

            //Start loop
            bool isRunning = true;
            while (isRunning)
            {
                DisplayStartMenu();
                string choice = Console.ReadLine();

                string name = "";
                string password = "";
                

                switch(choice)
                {
                    case "1":
                        Console.WriteLine("Register new user");

                        Console.Write("Enter username: ");
                        name = Console.ReadLine();

                        Console.Write("Enter password: ");
                        password = Console.ReadLine();

                        shopManager.RegisterCustomer(name, password);
                        break;

                    case "2":
                        while (currentCustomer == null) //While loop bara på password???
                        {
                            Console.WriteLine("Login");
                            Console.WriteLine("(Write exit to return to start menu)");

                            Console.Write("Enter username: ");
                            name = Console.ReadLine();
                            if (IsExit(name)) break;

                            Console.Write("Enter password: ");
                            password = Console.ReadLine();
                            if (IsExit(name)) break;

                            currentCustomer = shopManager.Login(name, password);
                        }
                        break;

                    case "3":
                        Console.WriteLine("Exit");
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("Invaild selection");
                        break;
                }

                //Store loop
                while (currentCustomer != null)
                {
                    DisplayStoreMenu();
                    string choice1 = Console.ReadLine();

                    switch (choice1)
                    {
                        case "1":
                            //Product list
                            // Product loop m val (Add by number, Go back)
                            bool buyMenu = true;
                            while (buyMenu)
                            {
                                shopManager.DisplayProducts();

                                Console.Write("Enter product number: ");
                                int pNumber = int.Parse(Console.ReadLine());
                            }
                            
                            break;
                        case "2":
                            break;
                        case "3":
                            break;
                        case "4":
                            break;
                        case "5":
                            break;
                        default:
                            Console.WriteLine("Invalid selection");
                            break;
                    }
                }
            }
        }

        public static void DisplayStartMenu()
        {
            Console.WriteLine("[1] Register new customer");
            Console.WriteLine("[2] Login");
            Console.WriteLine("[3] Exit");
        }

        public static void DisplayStoreMenu()
        {
            Console.WriteLine("[1] Buy products");
            Console.WriteLine("[2] Cart");
            Console.WriteLine("[3] Checkout");
            Console.WriteLine("[4] User profile");
            Console.WriteLine("[5] Log out");
        }

        public static bool IsExit(string input)
        {
            return input.Equals("exit", StringComparison.OrdinalIgnoreCase);
        }
    }
}
