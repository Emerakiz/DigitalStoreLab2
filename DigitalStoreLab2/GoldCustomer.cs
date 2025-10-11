using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalStoreLab2
{
    public class GoldCustomer : Customer
    {
        public GoldCustomer(string name, string password) : base(name, password)
        {
        }

        public override double Discount()
        {
            return 0.85; //15%
        }

        public override string Type()
        {
            return "Gold member";
        }
        public override string ToString()
        {
            return $"Gold Customer: {base.ToString}\n";
        }
    }
}
