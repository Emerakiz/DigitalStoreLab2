using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalStoreLab2
{
    public class Customer
    {
        public string Name { get; private set; }
        private string Password { get; set; }

        private List<Product> _cart;
        public List<Product> Cart { get { return _cart; } }

        public Customer(string name, string password)
        {
            Name = name;
            Password = password;
            _cart = new List<Product>();
        }

        public bool VerifyPassword(string password)
        {
            if (this.Password == password)
            {
                return true;
            }
            else
            {
                return false;
            }
                
        }


        public override string ToString()
        {
            //Gör snygg (metod för display o spara som skit för return)
            return $"{Name} {Password} | {Cart}";
        }
    }
}
