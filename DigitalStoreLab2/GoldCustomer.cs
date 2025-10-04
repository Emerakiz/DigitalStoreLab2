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

        //Rabatt på hela köp
    }
}
