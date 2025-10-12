using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalStoreLab2
{
    public static class CustomerFileHandler
    {
        public static void SaveCustomers(List<Customer> customers, string filePath)
        {
            var lines = new List<string>();

            foreach (var c in customers)
            {
                string type = "Customer";
                if (c is GoldCustomer)
                {
                    type = "GoldCustomer";
                }
                else if (c is SilverCustomer)
                {
                    type = "SilverCustomer";
                }
                else if (c is BronzeCustomer)
                {    
                    type = "BronzeCustomer";
                }
                
                lines.Add($"{type};{c.Name};{c.GetPassword()};{c.PreferredCurrency}");
            }

            File.WriteAllLines(filePath, lines);
        }

        //Load existing customers from text file
        public static List<Customer> LoadCustomers(string filePath)
        {
            var customers = new List<Customer>();

            if (!File.Exists(filePath))
            {
                return customers;
            }

            var lines = File.ReadAllLines(filePath);

            foreach (var line in lines)
            {
                var parts = line.Split(';');

                string type = parts[0];
                string name = parts[1];
                string password = parts[2];
                string currencyPreferred = parts[3];

                Currency currency = Currency.SEK;
                Enum.TryParse(currencyPreferred, out currency);

                Customer customer;

                //Create new customers
                switch (type)
                {
                    case "GoldCustomer":
                        customer = new GoldCustomer(name, password);
                        break;
                    case "SilverCustomer":
                        customer = new SilverCustomer(name, password);
                        break;
                    case "BronzeCustomer":
                        customer = new BronzeCustomer(name, password);
                        break;
                    default:
                        customer = new Customer(name, password);
                        break;
                }

                customer.SetCurrency(currency);
                customers.Add(customer);
            }

            return customers;
        }
    }
}

