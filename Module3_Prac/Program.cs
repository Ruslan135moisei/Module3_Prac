using System;
using System.Collections.Generic;
namespace OnlineShop
{
    public interface IPayment { void ProcessPayment(double amount); }
    public interface IDelivery { void DeliverOrder(Order order); }
    public interface INotification { void SendNotification(string message); }
    public interface IDiscount { double Apply(double amount); }
    public class Product
    {
        public string Name { get; }
        public double Price { get; }
        public Product(string name, double price) { Name = name; Price = price; }
    }
    public class Order
    {
        private List<Product> _items = new List<Product>();
        public IPayment Payment { get; set; }
        public IDelivery Delivery { get; set; }
        public INotification Notification { get; set; }
        public IDiscount Discount { get; set; }
        public void AddProduct(Product p) => _items.Add(p);
        public double CalculateTotal()
        {
            double sum = 0;
            foreach (var item in _items) sum += item.Price;
            return Discount != null ? Discount.Apply(sum) : sum;
        }
        public void Complete()
        {
            double total = CalculateTotal();
            Payment.ProcessPayment(total);
            Delivery.DeliverOrder(this);
            Notification?.SendNotification($"Ваш заказ на сумму {total} $ успешно оформлен.");
        }
    }
    public class CreditCardPayment : IPayment
    {
        public void ProcessPayment(double amount) => Console.WriteLine($"Оплата картой: {amount} $");
    }
    public class PayPalPayment : IPayment
    {
        public void ProcessPayment(double amount) => Console.WriteLine($"Оплата через PayPal: {amount} $");
    }
    public class CourierDelivery : IDelivery
    {
        public void DeliverOrder(Order order) => Console.WriteLine("Доставка курьером выполнена.");
    }
    public class PostDelivery : IDelivery
    {
        public void DeliverOrder(Order order) => Console.WriteLine("Заказ отправлен по почте.");
    }
    public class EmailNotification : INotification
    {
        public void SendNotification(string message) => Console.WriteLine($"Email: {message}");
    }
    public class SmsNotification : INotification
    {
        public void SendNotification(string message) => Console.WriteLine($"SMS: {message}");
    }
    public class NoDiscount : IDiscount
    {
        public double Apply(double amount) => amount;
    }
    public class PercentDiscount : IDiscount
    {
        private double _percent;
        public PercentDiscount(double percent) { _percent = percent; }
        public double Apply(double amount) => amount * (1 - _percent);
    }
    class Program
    {
        static void Main()
        {
            var order = new Order
            {
                Payment = new CreditCardPayment(),
                Delivery = new CourierDelivery(),
                Notification = new EmailNotification(),
                Discount = new PercentDiscount(0.1) // 10% скидка
            };

            order.AddProduct(new Product("Ноутбук", 1000));
            order.AddProduct(new Product("Мышь", 50));

            order.Complete();
        }
    }
}