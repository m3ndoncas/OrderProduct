using ProductOrdem.Entities;
using ProductOrdem.Entities.Enum;

namespace ProductOrdem
{
    class Program
    {
        static void Main(String[] args)
        {
            DateTime date = DateTime.Now;


            Console.WriteLine("Enter client data: ");
            Console.Write("Name: ");
            string name = Console.ReadLine();
            Console.Write("Email: ");
            string email = Console.ReadLine();
            Console.Write("Birth date (DD/MM/YYYY): ");
            string birth = Console.ReadLine();

            Client client = new Client
            {
                Name = name,
                Email = email,
                BirthDate = birth
            };

            Order order = new Order
            {
                Client = client,
                Moment = date,
                Status = OrderStatus.pendding_payment
            };

            Console.WriteLine("How many items to this order? ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine($"Enter #{i} item data: ");
                Console.Write("Product name: ");
                string prodName = Console.ReadLine();
                Console.Write("Product price: ");
                double prodPrice = double.Parse(Console.ReadLine());

                Product product = new Product
                {
                    Name = prodName,
                    Price = prodPrice,
                };

                Console.Write("Quantity: ");
                int quantity = int.Parse(Console.ReadLine());

                OrderItem newOrder = new OrderItem(product, quantity, prodPrice);
                order.AddItem(newOrder);

            }

            Console.WriteLine(order);
        }

    }
}