using System;
using System.Collections.Generic;

namespace ArtStore
{
    public abstract class Mediator
    {
        public abstract void Notify(object sender, string message, object data = null);
    }

    public class StoreMediator : Mediator
    {
        private Customer _customer;
        private Warehouse _warehouse;
        private PaymentSystem _payment;
        private DeliveryService _delivery;

        public Customer Customer { set => _customer = value; }
        public Warehouse Warehouse { set => _warehouse = value; }
        public PaymentSystem Payment { set => _payment = value; }
        public DeliveryService Delivery { set => _delivery = value; }

        public override void Notify(object sender, string message, object data = null)
        {
            if (sender == null) return;
            if (string.IsNullOrEmpty(message)) return;

            switch (message)
            {
                case "Поиск":
                    if (data is string query)
                        _warehouse.FindProducts(query);
                    break;

                case "Товары найдены":
                    if (data is List<Product> products)
                        _customer.ShowProducts(products);
                    break;

                case "Купить":
                    if (data is List<Product> cart)
                        _payment.ProcessOrder(cart);
                    break;

                case "Оплачено":
                    if (data is List<Product> paidItems)
                        _warehouse.ReserveProducts(paidItems);
                    break;

                case "Зарезервировано":
                    if (data is List<Product> reservedItems)
                        _delivery.Deliver(reservedItems);
                    break;

                case "Доставлено":
                    _customer.ConfirmDelivery();
                    break;
            }
        }
    }

    public abstract class Component
    {
        protected Mediator _mediator;
        public Component(Mediator mediator) => _mediator = mediator;
    }

    public class Product
    {
        public string Name { get; set; }
        public int Price { get; set; }
        public override string ToString() => $"{Name} - {Price} руб.";
    }

    public class Customer : Component
    {
        private List<Product> _cart = new List<Product>();
        
        public Customer(Mediator mediator) : base(mediator) { }

        public void Search(string query)
        {
            Console.WriteLine($"Клиент ищет: {query}");
            _mediator.Notify(this, "Поиск", query);
        }

        public void ShowProducts(List<Product> products)
        {
            Console.WriteLine("\nНайдены товары:");
            foreach (var p in products)
                Console.WriteLine($"  {p}");

            _cart.AddRange(products);
            Console.WriteLine($"В корзине: {_cart.Count} товаров");
        }

        public void Buy()
        {
            Console.WriteLine("\nОформление заказа...");
            _mediator.Notify(this, "Купить", _cart);
        }

        public void ConfirmDelivery()
        {
            Console.WriteLine("Клиент получил заказ. Спасибо!");
        }
    }

    public class Warehouse : Component
    {
        private List<Product> _products = new List<Product>
        {
            new Product { Name = "Масляные краски", Price = 1200 },
            new Product { Name = "Акварельная бумага", Price = 850 },
            new Product { Name = "Кисти соболь", Price = 650 },
            new Product { Name = "Холст 50x70", Price = 1200 }
        };

        public Warehouse(Mediator mediator) : base(mediator) { }

        public void FindProducts(string query)
        {
            Console.WriteLine($"\nСклад ищет: {query}");
            var found = _products.FindAll(p => p.Name.Contains(query));
            _mediator.Notify(this, "Товары найдены", found);
        }

        public void ReserveProducts(List<Product> items)
        {
            Console.WriteLine("\nРезервирование товаров:");
            foreach (var item in items)
                Console.WriteLine($"  Резерв: {item.Name}");
            
            _mediator.Notify(this, "Зарезервировано", items);
        }
    }

    public class PaymentSystem : Component
    {
        public PaymentSystem(Mediator mediator) : base(mediator) { }

        public void ProcessOrder(List<Product> cart)
        {
            int total = 0;
            Console.WriteLine("\nОплата:");
            foreach (var item in cart)
            {
                Console.WriteLine($"  {item.Name} - {item.Price} руб.");
                total += item.Price;
            }
            Console.WriteLine($"Итого: {total} руб.");
            
            _mediator.Notify(this, "Оплачено", cart);
        }
    }

    public class DeliveryService : Component
    {
        public DeliveryService(Mediator mediator) : base(mediator) { }

        public void Deliver(List<Product> items)
        {
            Console.WriteLine("\nДоставка:");
            foreach (var item in items)
                Console.WriteLine($"  Везу: {item.Name}");
            
            _mediator.Notify(this, "Доставлено");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("МАГАЗИН ХУДОЖЕСТВЕННЫХ МАТЕРИАЛОВ\n");
            
            var mediator = new StoreMediator();
            
            var customer = new Customer(mediator);
            var warehouse = new Warehouse(mediator);
            var payment = new PaymentSystem(mediator);
            var delivery = new DeliveryService(mediator);
            
            mediator.Customer = customer;
            mediator.Warehouse = warehouse;
            mediator.Payment = payment;
            mediator.Delivery = delivery;
            
            customer.Search("краски");
            customer.Buy();
            
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("ОТВЕТ НА ВОПРОС:");
            Console.WriteLine("1. Проверка типов данных");
            Console.WriteLine("2. Проверка на null");
            Console.WriteLine("3. Валидация сообщений");
            Console.WriteLine("4. Безопасное приведение типов");
        }
    }
}