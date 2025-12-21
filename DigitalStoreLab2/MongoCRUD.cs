using MongoDB.Driver;
using MongoDB.Driver.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalStoreLab2
{
    public class MongoCRUD
    {
        // MongoDB Database Object
        private readonly IMongoDatabase db;

        // Constructor
        public MongoCRUD(string database)
        {
            var client = new MongoClient();
            db = client.GetDatabase(database);
        }

        private IMongoCollection<T> Collection<T>(string table)
        {
            return db.GetCollection<T>(table);
        }



        // -- Products --

        // Create
        public async Task AddProduct(string table, Product product)
        {
            var collection = db.GetCollection<Product>("Products");
            await collection.InsertOneAsync(product);
        }

        // Read
        public async Task<List<Product>> GetAllProducts(string table)
        {
            var collection = db.GetCollection<Product>("Products");
            return await collection.AsQueryable().ToListAsync();
        }

        // Update
        public async Task<Product> UpdateProduct(string table, string id, Product updatedProduct)
        {
            var collection = db.GetCollection<Product>("Products");

            updatedProduct.Id = id;
            var result = await collection.ReplaceOneAsync(x => x.Id == id, updatedProduct);
            if (result.MatchedCount == 0)
            {
                return null;
            }

            Console.WriteLine("Updated product");
            return updatedProduct;
        }

        // Delete

        public async Task<string> DeleteProduct(string table, string id)
        {
            var collection = db.GetCollection<Product>(table);

            await collection.DeleteOneAsync(x => x.Id == id);
            return "Product was deleted.";
        }
        public async Task<string> DeleteAllProducts(string table)
        {
            var collection = db.GetCollection<Product>(table);
            await collection.DeleteManyAsync(_ => true);
            return "All products were deleted.";
        }



        // -- Customers --

        // Create
        public async Task AddCustomer(string table, Customer customer)
        {
            var collection = db.GetCollection<Customer>("Customers");
            await collection.InsertOneAsync(customer);
        }

        // Read
        public async Task<List<Customer>> GetAllCustomers(string table)
        {
            var collection = db.GetCollection<Customer>("Customers");
            return await collection.AsQueryable().ToListAsync();
        }

        // Update
        public async Task<Customer> UpdateCustomer(string table, string id, Customer updatedCustomer)
        {
            var collection = db.GetCollection<Customer>("Customers");
            updatedCustomer.Id = id;
            var result = await collection.ReplaceOneAsync(x => x.Id == id, updatedCustomer);
            if (result.MatchedCount == 0)
            {
                return null;
            }
            Console.WriteLine("Updated customer");
            return updatedCustomer;
        }

        // Delete
        public async Task<string> DeleteCustomer(string table, string id)
        {
            var collection = db.GetCollection<Customer>(table);
            await collection.DeleteOneAsync(x => x.Id == id);
            return "Customer was deleted.";
        }

        //  Get
        public async Task<Customer> GetCustomerByName(string table, string name)
        {
            return await Collection<Customer>(table).Find(x => x.Name == name).FirstOrDefaultAsync();
        }

    }


}
