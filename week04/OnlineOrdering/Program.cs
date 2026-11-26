using System;
class Program
{
    static void Main(string[] args)
    {
        Order order1 = new Order(new Customer("John Smith", new Address("125 Main Street", "Miami", "Florida", "USA")));
        order1.AddProduct(new Product("Keyboard", "P001", 25m, 2));
        order1.AddProduct(new Product("Mouse", "P002", 15m, 1));
        order1.AddProduct(new Product("Headphones", "P003", 40m, 1));
        Order order2 = new Order(new Customer("Carlos Perez", new Address("25 Duarte Avenue", "Santo Domingo", "Santo Domingo", "Dominican Republic")));
        order2.AddProduct(new Product("Monitor", "P004", 150m, 1));
        order2.AddProduct(new Product("USB Cable", "P005", 5m, 3));
        order2.AddProduct(new Product("Webcam", "P006", 30m, 2));
        DisplayOrder(order1, 1);
        DisplayOrder(order2, 2);
    }
    static void DisplayOrder(Order order, int number)
    {
        Console.WriteLine($"===== ORDER {number} =====");
        Console.WriteLine("Packing Label:\n" + order.GetPackingLabel());
        Console.WriteLine("Shipping Label:\n" + order.GetShippingLabel());
        Console.WriteLine($"Total Price: ${order.GetTotalCost():F2}\n");
    }
}
