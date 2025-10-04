using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalStoreLab2
{
    public class Product
    {
        public string Name { get; private set; }
        public double Price { get; private set; } 
        public string Category { get; private set; }

        public Product(string name, double price, string category)
        {
            Name = name;
            Price = price;
            Category = category;
        }
        public override string ToString()
        {
            return $"{Name} {Price}"; //Gör finare
        }

        public void GetCurrency(string currency)
        {
            
        }
    }
}
