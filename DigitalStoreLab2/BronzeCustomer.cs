using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalStoreLab2
{
    public class BronzeCustomer : Customer
    {
        public BronzeCustomer(string name, string password) : base(name, password)
        {
        }

        public override double Discount()
        {
            return 0.95; //5%
        }

        public override string Type()
        {
            return "Bronze member";
        }
        public override string ToString()
        {
            return $"Bronze Customer: {base.ToString()}\n";
        }
    }
}
