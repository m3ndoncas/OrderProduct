using System.Globalization;
using System.Text;
using ProductOrdem.Entities.Enum;

namespace ProductOrdem.Entities
{
    internal class Order
    {
        public DateTime Moment { get; set; }
        public OrderStatus Status { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public Client Client { get; set; }

        public Order()
        {

        }

        public Order(Client client, DateTime moment, OrderStatus status)
        {
            Client = client;
            Moment = moment;
            Status = status;
        }

        public void AddItem(OrderItem item)
        {
            Items.Add(item);
        }

        public void RemoveItem(OrderItem item) 
        {
            Items.Remove(item);
        }

        public double Total()
        {
            double sum = 0.0;
            foreach (OrderItem item in Items)
            {
                sum += item.SubTotal();
            }

            return sum;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("ORDER SUMMARY: ");
            sb.Append("Order moment: ");
            sb.AppendLine(Moment.ToString());
            sb.Append("Order status: ");
            sb.AppendLine(Status.ToString());
            sb.Append("Client: ");
            sb.Append(Client.Name);
            sb.Append(" ");
            sb.Append(Client.BirthDate);
            sb.Append(" - ");
            sb.AppendLine(Client.Email);
            sb.AppendLine("Order: ");
            foreach (OrderItem item in Items)
            {
                sb.Append(item.Product.Name.ToString());
                sb.Append(", $");
                sb.Append(item.Price.ToString());
                sb.Append(", Quantity: ");
                sb.Append(item.Quantity.ToString());
                sb.Append(", SubTotal: $");
                sb.AppendLine(item.SubTotal().ToString("F2"));
            }
            sb.Append("Total price: $");
            sb.AppendLine(Total().ToString("F2"));

            return sb.ToString();



        }

    }
}
