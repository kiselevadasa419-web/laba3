using System;

public abstract class PaymentStrategy
{
    public abstract void ProcessPayment(decimal amount);
}

public class CreditCardPayment : PaymentStrategy
{
    public override void ProcessPayment(decimal amount)
    {
        Console.WriteLine($"Обработка оплаты кредитной картой на сумму {amount:C}");
    }
}

public class PayPalPayment : PaymentStrategy
{
    public override void ProcessPayment(decimal amount)
    {
        Console.WriteLine($"Обработка оплаты через PayPal на сумму {amount:C}");
    }
}

public class CashOnDeliveryPayment : PaymentStrategy
{
    public override void ProcessPayment(decimal amount)
    {
        Console.WriteLine($"Оплата наличными при получении на сумму {amount:C}");
    }
}

public class SberbankOnlinePayment : PaymentStrategy
{
    public override void ProcessPayment(decimal amount)
    {
        Console.WriteLine($"Обработка оплаты через Сбербанк Онлайн на сумму {amount:C}");
        Console.WriteLine("Выполняется запрос к API Сбербанка...");
    }
}

// Класс заказа
public class Order
{
    private PaymentStrategy _paymentStrategy;
    public decimal TotalAmount { get; private set; }

    public Order(decimal totalAmount)
    {
        TotalAmount = totalAmount;
    }

    public void SetPaymentStrategy(PaymentStrategy paymentStrategy)
    {
        _paymentStrategy = paymentStrategy;
    }

    public void ProcessOrder()
    {
        if (_paymentStrategy == null)
        {
            Console.WriteLine("Ошибка: метод оплаты не выбран!");
            return;
        }

        Console.WriteLine($"\nОбработка заказа на сумму {TotalAmount:C}");
        _paymentStrategy.ProcessPayment(TotalAmount);
        Console.WriteLine("Заказ успешно обработан!");
    }
}

class Program
{
    static void Main()
    {
        
        ShowInstruction();
        
        var order = new Order(1500.50m);
        
        while (true)
        {
            Console.WriteLine("\nВыберите метод оплаты:");
            Console.WriteLine("1. Кредитная карта");
            Console.WriteLine("2. PayPal");
            Console.WriteLine("3. Наложенный платеж");
            Console.WriteLine("4. Сбербанк Онлайн");
            Console.WriteLine("5. Показать инструкцию добавления нового метода");
            Console.WriteLine("6. Выход");
            Console.Write("Ваш выбор: ");
            
            var choice = Console.ReadLine();
            
            if (choice == "6") break;
            
            switch (choice)
            {
                case "1":
                    order.SetPaymentStrategy(new CreditCardPayment());
                    order.ProcessOrder();
                    break;
                case "2":
                    order.SetPaymentStrategy(new PayPalPayment());
                    order.ProcessOrder();
                    break;
                case "3":
                    order.SetPaymentStrategy(new CashOnDeliveryPayment());
                    order.ProcessOrder();
                    break;
                case "4":
                    order.SetPaymentStrategy(new SberbankOnlinePayment());
                    order.ProcessOrder();
                    break;
                case "5":
                    ShowInstruction();
                    break;
                default:
                    Console.WriteLine("Неверный выбор!");
                    continue;
            }
        }
    }
    
    static void ShowInstruction()
    {
        Console.WriteLine("ИНСТРУКЦИЯ ПО ДОБАВЛЕНИЮ НОВОГО МЕТОДА ОПЛАТЫ:");
        Console.WriteLine(@"1. Создайте новый класс, наследующий от PaymentStrategy:
   public class НовыйМетодОплаты : PaymentStrategy
   {
       public override void ProcessPayment(decimal amount)
       {
           Console.WriteLine($""Обработка оплаты новым методом на сумму {amount:C}"");
       }
   }

2. В методе Main() добавьте новый пункт в меню выбора:
   case ""X"":
       order.SetPaymentStrategy(new НовыйМетодОплаты());
       order.ProcessOrder();
       break;

3. Обновите текст меню, добавив новый вариант выбора с номером X

4. При необходимости добавьте дополнительные параметры в конструктор 
   нового класса и запросите их у пользователя

Пример для криптовалюты:
   public class CryptocurrencyPayment : PaymentStrategy
   {
       private string _walletAddress;
       
       public CryptocurrencyPayment(string walletAddress)
       {
           _walletAddress = walletAddress;
       }
       
       public override void ProcessPayment(decimal amount)
       {
           Console.WriteLine($""Отправка {amount} BTC на адрес {_walletAddress}"");

       }
   }
");
    }
}