using System;

abstract class Handler
{
    protected Handler nextHandler;

    public void SetNext(Handler handler)
    {
        nextHandler = handler;
    }

    public abstract void HandleRequest(ReturnRequest request);
}

class ManagerHandler : Handler
{
    public override void HandleRequest(ReturnRequest request)
    {
        if (request.Amount <= 1000)
        {
            Console.WriteLine($"\nМенеджер обработал запрос на сумму {request.Amount}₽");
            Console.WriteLine($"  Причина: {request.Reason}");
            Console.WriteLine($"  Статус: ОДОБРЕНО менеджером");
        }
        else if (nextHandler != null)
        {
            Console.WriteLine($"\nМенеджер: сумма слишком большая ({request.Amount}₽ > 1000₽)");
            Console.WriteLine("  Передаю запрос руководителю...");
            nextHandler.HandleRequest(request);
        }
        else
        {
            Console.WriteLine($"\nМенеджер не может обработать запрос");
        }
    }
}

class SupervisorHandler : Handler
{
    public override void HandleRequest(ReturnRequest request)
    {
        if (request.Amount <= 5000)
        {
            Console.WriteLine($"\n✓ Руководитель обработал запрос на сумму {request.Amount}₽");
            Console.WriteLine($"  Причина: {request.Reason}");
            Console.WriteLine($"  Статус: ОДОБРЕНО руководителем");
        }
        else if (nextHandler != null)
        {
            Console.WriteLine($"\n→ Руководитель: сумма слишком большая ({request.Amount}₽ > 5000₽)");
            Console.WriteLine("  Передаю запрос в службу поддержки...");
            nextHandler.HandleRequest(request);
        }
        else
        {
            Console.WriteLine($"\n✗ Руководитель не может обработать запрос");
        }
    }
}

class SupportHandler : Handler
{
    public override void HandleRequest(ReturnRequest request)
    {
        if (request.Amount <= 20000)
        {
            Console.WriteLine($"\nСлужба поддержки обработала запрос на сумму {request.Amount}₽");
            Console.WriteLine($"  Причина: {request.Reason}");
            Console.WriteLine($"  Статус: ОДОБРЕНО службой поддержки");
        }
        else if (nextHandler != null)
        {
            nextHandler.HandleRequest(request);
        }
        else
        {
            Console.WriteLine($"\nСлужба поддержки: сумма {request.Amount}₽ превышает лимит в 20000₽");
            Console.WriteLine("  Запрос не может быть обработан автоматически");
            Console.WriteLine("  Требуется рассмотрение специальной комиссией");
        }
    }
}

class ReturnRequest
{
    private static int lastId = 0;
    
    public int Id { get; }
    public decimal Amount { get; set; }
    public string Reason { get; set; }

    public ReturnRequest(decimal amount, string reason)
    {
        Id = ++lastId;
        Amount = amount;
        Reason = reason;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("ИНТЕРАКТИВНАЯ СИСТЕМА ОБРАБОТКИ ЗАПРОСОВ НА ВОЗВРАТ\n");
        
        var manager = new ManagerHandler();
        var supervisor = new SupervisorHandler();
        var support = new SupportHandler();
        
        manager.SetNext(supervisor);
        supervisor.SetNext(support);
        
        Console.WriteLine("Лимиты обработчиков:");
        Console.WriteLine("• Менеджер: до 1,000 ₽");
        Console.WriteLine("• Руководитель: до 5,000 ₽");
        Console.WriteLine("• Служба поддержки: до 20,000 ₽");
        Console.WriteLine();
        
        Console.WriteLine("\n" + new string('=', 50));
        Console.WriteLine("ПРИМЕР ОБРАБОТКИ ЗАПРОСА");
        Console.WriteLine(new string('=', 50));
        
        try
        {
            Console.Write("Введите сумму возврата (₽): ");
            decimal amount = decimal.Parse(Console.ReadLine());
            
            Console.Write("Введите причину возврата: ");
            string reason = Console.ReadLine();
            
            var request = new ReturnRequest(amount, reason);
            
            Console.WriteLine($"\nОбработка запроса #{request.Id}...");
            Console.WriteLine($"Сумма: {amount}₽");
            Console.WriteLine($"Причина: {reason}");
            
            manager.HandleRequest(request);
        }
        catch (FormatException)
        {
            Console.WriteLine("Ошибка! Введите корректную сумму.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
        
        Console.WriteLine("ВОПРОС ИЗ ЗАДАНИЯ:");
        Console.WriteLine("Как вы будете обрабатывать ситуацию, когда запрос не обрабатывается");
        Console.WriteLine("ни одним из обработчиков? Какие изменения внесете в систему?");
        Console.WriteLine("\nОТВЕТ:");
        Console.WriteLine("Для обработки таких ситуаций я добавлю:");
        Console.WriteLine("1. Финальный обработчик DefaultHandler - будет принимать все необработанные запросы");
        Console.WriteLine("2. Логирование в базу данных или файл для анализа исключительных случаев");
        Console.WriteLine("3. Уведомление администратора (email/telegram) о запросах сверх лимитов");
        Console.WriteLine("4. Возможность ручного назначения ответственного через веб-интерфейс");
        Console.WriteLine("5. Очередь ожидания для запросов, требующих дополнительного рассмотрения");
        Console.WriteLine("\nПример кода DefaultHandler:");
        Console.WriteLine("class DefaultHandler : Handler {");
        Console.WriteLine("    public override void HandleRequest(ReturnRequest request) {");
        Console.WriteLine("        Console.WriteLine(\"Запрос передан на ручное рассмотрение\");");
        Console.WriteLine("        // Логирование, уведомление администратора и т.д.");
        Console.WriteLine("    }");
        Console.WriteLine("}");
        
        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}