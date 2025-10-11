using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalStoreLab2
{
    public class SilverCustomer : Customer
    {
        public SilverCustomer(string name, string password) : base(name, password)
        {
        }
        public override double Discount()
        {
            return 0.90; //10%
        }

        public override string Type()
        {
            return "Silver member";
        }
        public override string ToString()
        {
            return $"Silver Customer: {base.ToString}\n";
        }
    }
}
