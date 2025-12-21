using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalStoreLab2
{
    public enum Currency
    {
        SEK, EUR, USD
    }
    public class Customer
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string Name { get; private set; }
        public string Password { get; set; }

        public Currency PreferredCurrency { get; private set; } = Currency.SEK;

        public List<CartItem> Cart { get; set; }

        public Customer(string name, string password)
        {
            Name = name;
            Password = password;
            Cart = new List<CartItem>();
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

        public string GetPassword()
        {
            return Password;
        }
        public virtual string Type()
        {
            return "Regular member";
        }
        public virtual double Discount()
        {
            return 1;
        }
        public override string ToString()
        {
            return $"Username: {Name} | Password: {Password} | Current cart amount: {Cart.Count}";
        }

        public void SetCurrency(Currency newCurrency)
        {
            PreferredCurrency = newCurrency;
        }
    }
}
