using System;

namespace ReturnSystem
{
    // Запрос на возврат
    public class ReturnRequest
    {
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public string Reason { get; set; }
        public int DaysSincePurchase { get; set; }
        public bool IsDamaged { get; set; }
        public string Status { get; set; } = "Не обработан";
    }

    // Базовый обработчик
    public abstract class Handler
    {
        protected Handler _nextHandler;

        public void SetNext(Handler handler)
        {
            _nextHandler = handler;
        }

        public virtual void HandleRequest(ReturnRequest request)
        {
            if (CanHandle(request))
            {
                Process(request);
            }
            else if (_nextHandler != null)
            {
                _nextHandler.HandleRequest(request);
            }
            else
            {
                DefaultHandle(request);
            }
        }

        protected abstract bool CanHandle(ReturnRequest request);
        protected abstract void Process(ReturnRequest request);

        protected virtual void DefaultHandle(ReturnRequest request)
        {
            request.Status = "Отклонен: никто не может обработать";
            Console.WriteLine($"Запрос не обработан. Товар: {request.ProductName}");
        }
    }

    // Менеджер
    public class ManagerHandler : Handler
    {
        protected override bool CanHandle(ReturnRequest request)
        {
            return request.DaysSincePurchase <= 14 && 
                   request.Price <= 5000 && 
                   !request.IsDamaged;
        }

        protected override void Process(ReturnRequest request)
        {
            request.Status = "Одобрен менеджером";
            Console.WriteLine($"Менеджер одобрил возврат: {request.ProductName} ({request.Price} руб.)");
        }
    }

    // Руководитель
    public class SupervisorHandler : Handler
    {
        protected override bool CanHandle(ReturnRequest request)
        {
            return request.DaysSincePurchase <= 30 && 
                   request.Price <= 15000;
        }

        protected override void Process(ReturnRequest request)
        {
            request.Status = "Одобрен руководителем";
            Console.WriteLine($"Руководитель одобрил возврат: {request.ProductName}");
        }
    }

    // Служба поддержки
    public class SupportHandler : Handler
    {
        protected override bool CanHandle(ReturnRequest request)
        {
            return request.DaysSincePurchase <= 90;
        }

        protected override void Process(ReturnRequest request)
        {
            if (request.IsDamaged)
            {
                request.Status = "Частичный возврат (товар поврежден)";
                Console.WriteLine($"Поддержка: частичный возврат за {request.ProductName}");
            }
            else
            {
                request.Status = "Одобрен поддержкой";
                Console.WriteLine($"Поддержка одобрила возврат: {request.ProductName}");
            }
        }
    }

    public class FinalHandler : Handler
    {
        protected override bool CanHandle(ReturnRequest request)
        {
            return true; 
        }

        protected override void Process(ReturnRequest request)
        {
            if (request.DaysSincePurchase > 365)
            {
                request.Status = "Отказ: прошло больше года";
                Console.WriteLine($"Окончательный отказ: с покупки прошло {request.DaysSincePurchase} дней");
            }
            else
            {
                request.Status = "На рассмотрении администрации";
                Console.WriteLine($"Запрос передан администрации: {request.ProductName}");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("СИСТЕМА ОБРАБОТКИ ВОЗВРАТОВ\n");

            // Создаем цепочку
            var manager = new ManagerHandler();
            var supervisor = new SupervisorHandler();
            var support = new SupportHandler();
            var final = new FinalHandler();

            manager.SetNext(supervisor);
            supervisor.SetNext(support);
            support.SetNext(final);

            // Тестовые запросы
            var requests = new[]
            {
                new ReturnRequest 
                { 
                    ProductName = "Масляные краски", 
                    Price = 1200, 
                    DaysSincePurchase = 5,
                    Reason = "Не подошел цвет"
                },
                new ReturnRequest 
                { 
                    ProductName = "Мольберт", 
                    Price = 8000, 
                    DaysSincePurchase = 20,
                    Reason = "Трещина в ножке",
                    IsDamaged = true
                },
                new ReturnRequest 
                { 
                    ProductName = "Холсты набор", 
                    Price = 300, 
                    DaysSincePurchase = 60,
                    Reason = "Нарушена упаковка"
                },
                new ReturnRequest 
                { 
                    ProductName = "Этюдник", 
                    Price = 25000, 
                    DaysSincePurchase = 10,
                    Reason = "Не понравился"
                },
                new ReturnRequest 
                { 
                    ProductName = "Краски 2018 года", 
                    Price = 500, 
                    DaysSincePurchase = 800,
                    Reason = "Просрочены"
                }
            };

            // Обрабатываем все запросы
            foreach (var request in requests)
            {
                Console.WriteLine($"\nЗапрос на возврат: {request.ProductName}");
                Console.WriteLine($"Цена: {request.Price} руб., Дней: {request.DaysSincePurchase}, Поврежден: {request.IsDamaged}");
                manager.HandleRequest(request);
                Console.WriteLine($"Статус: {request.Status}");
            }

            Console.WriteLine("ОТВЕТ НА ВОПРОС:");
            Console.WriteLine("Если запрос не обрабатывается цепочкой:");
            Console.WriteLine("1. Добавляем FinalHandler в конец цепочки");
            Console.WriteLine("2. DefaultHandle() в базовом классе - fallback обработка");
            Console.WriteLine("3. FinalHandler принимает ВСЕ оставшиеся запросы");
            Console.WriteLine("4. Логируем необработанные запросы для анализа");
            Console.WriteLine("5. Можно добавить уведомление администратора");
        }
    }
}