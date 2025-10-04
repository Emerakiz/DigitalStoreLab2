using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalStoreLab2
{
    public class ShopManager
    {
        public List<Customer> customerList { get; private set; }
        public List<Product> productList { get; }

        public ShopManager()
        {
            customerList = new List<Customer>();
            productList = new List<Product>();
        }

        public void RegisterCustomer(string name, string password)
        {
            if(customerList.Any(c => c.Name == name))
            {
                Console.WriteLine("Username already exist");
            }
            else
            {
                customerList.Add(new Customer(name, password));
                Console.WriteLine($"{name} registered succefully!");
            }
        } 

        public Customer Login(string name, string password)
        {
            var found = customerList.FirstOrDefault(c => c.Name == name);
            if (found == null)
            {
                Console.WriteLine("User does not exist"); //Skriv ut, VIll du registrera ny kund istället? Teleport till de???
                return null;
            }
            if (!found.VerifyPassword(password))
            {
                Console.WriteLine("Wrong password. Try again...");
                return null;
            }

            Console.WriteLine($"Welcome {name}");
            Customer currentCustomer = found;
            return currentCustomer;
        }

        public void DisplayProducts() 
        {
            //Sort by category and alphabetical
            var categoryList = productList
                .OrderBy(p => p.Name)
                .GroupBy(p => p.Category)
                .OrderBy(g => g.Key);

            foreach (var category in categoryList) 
            {
                Console.WriteLine(category.Key);

                int index = 1;
                foreach(var product in category)
                {
                    Console.WriteLine($"{index}. {product.ToString()}");
                    index++;
                }
            }
        }

        public void AddToCart(Customer c, int pNumber)
        {
            

            Product selected = productList[pNumber];

            if (selected != null)
            {
                c.Cart.Add(selected);
            }
            else
            {
                Console.WriteLine("Invalid selection");
            }

            
        }

        public void RemoveFromcart(Customer c)
        {

        }

        public void ShowCart(Customer c)
        {

        }

        public void Checkout(Customer c)
        {

        }
    }
}
