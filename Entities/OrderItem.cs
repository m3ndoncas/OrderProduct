using System;
using System.Collections.Generic;
using System.Text;

namespace ProductOrdem.Entities
{
    internal class OrderItem
    {
        public int Quantity { get; set; }
        public double Price { get; set; }
        public Product Product { get; set; }

        public OrderItem()
        {

        }

        public OrderItem(Product product, int quantity, double price)
        {
            this.Product = product;
            this.Quantity = quantity;
            this.Price = price;
        }

        public double SubTotal()
        {
            return Quantity * Price;
        }
    }
}
