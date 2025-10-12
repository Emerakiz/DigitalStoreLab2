using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalStoreLab2
{
    public class CartItem
    {
        public Product Product { get; private set; }
        public int Quantity { get; private set; }

        public CartItem(Product product)
        {
            Product = product;
            Quantity = 1; ;
        }

        public void IncreaseQuantity()
        {
            Quantity++;
        }

        public void DecreaseQuantity()
        {
            Quantity--;
        }

        public double GetTotalPrice()
        {
            return Product.Price * Quantity;
        }

        public string ToString(Currency preferredCurrency)
        {
            double convertedPrice = ShopManager.ConvertCurrency(Product.Price, preferredCurrency);
            if (Quantity > 1)
            {
                return $"{Quantity + " " + Product, -25} {Quantity + "x*" + convertedPrice, 10} {GetTotalPrice(), 10}";
            }
            else
            {
                return $"{Quantity + " " + Product, -25} {"", 10} {convertedPrice, 10}"; 
            }
        }
    }
}
