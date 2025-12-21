using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalStoreLab2
{
    public enum Category {Dairy, Fruit, Meat, Beverage, CannedGods, Sweets, Bakery}
    public class Product
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string Name { get; private set; }
        public double Price { get; private set; } 
        public Category Category { get; private set; }
        

        public Product(string name, double price, Category category)
        {
            Name = name;
            Price = price;
            Category = category;
        }
        public override string ToString()
        {
            return $"{Name}";
        }

    }
}
