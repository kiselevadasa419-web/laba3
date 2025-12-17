using System;
using System.Collections.Generic;

public abstract class ProductComponent
{
    public string Name { get; set; }
    public double Price { get; set; }
    public double Weight { get; set; }
    
    public abstract void Accept(Visitor visitor);
}

public class Product : ProductComponent
{
    public Product(string name, double price, double weight)
    {
        Name = name;
        Price = price;
        Weight = weight;
    }
    
    public override void Accept(Visitor visitor)
    {
        visitor.VisitProduct(this);
    }
}

public class Box : ProductComponent
{
    private List<ProductComponent> _children = new List<ProductComponent>();
    
    public Box(string name)
    {
        Name = name;
    }
    
    public void Add(ProductComponent component)
    {
        _children.Add(component);
    }
    
    public override void Accept(Visitor visitor)
    {
        visitor.VisitBox(this);
        
        foreach (var child in _children)
        {
            child.Accept(visitor);
        }
    }
}

public abstract class Visitor
{
    public abstract void VisitProduct(Product product);
    public abstract void VisitBox(Box box);
}

public class DeliveryCostCalculator : Visitor
{
    private double _totalDeliveryCost = 0;
    private double _deliveryRatePerKg;
    private double _fixedFee;
    
    public DeliveryCostCalculator(double deliveryRatePerKg = 2.5, double fixedFee = 0)
    {
        _deliveryRatePerKg = deliveryRatePerKg;
        _fixedFee = fixedFee;
    }
    
    public override void VisitProduct(Product product)
    {
        double cost = product.Weight * _deliveryRatePerKg;
        _totalDeliveryCost += cost;
    }
    
    public override void VisitBox(Box box)
    {
    
    }
    
    public double GetTotalDeliveryCost()
    {
        return _totalDeliveryCost + _fixedFee;
    }
}

public class TaxCalculator : Visitor
{
    private double _totalTax = 0;
    private const double TAX_RATE = 0.2;
    
    public override void VisitProduct(Product product)
    {
        double tax = product.Price * TAX_RATE;
        _totalTax += tax;
    }
    
    public override void VisitBox(Box box)
    {
    
    }
    
    public double GetTotalTax()
    {
        return _totalTax;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Ответ на вопрос ===");
        Console.WriteLine("\nЧтобы добавить новые типы расчетов (например, скидки), необходимо создать новый класс-посетитель,");
        Console.WriteLine("который наследуется от абстрактного класса Visitor и реализует методы VisitProduct() и VisitBox().");
        Console.WriteLine("В этих методах размещается логика расчета скидок. Классы Product и Box не требуют изменений,");
        Console.WriteLine("так как они уже имеют метод Accept(), работающий с любым посетителем.");
        Console.WriteLine("\n" + new string('=', 60) + "\n");
        
        Console.WriteLine("=== Заказ арт-материалов ===\n");
        
        Product canvas = new Product("Холст 40x60см", 1200, 0.8);
        Product acrylicPaint = new Product("Акриловая краска набор 12 цветов", 2500, 1.2);
        Product brushes = new Product("Набор кистей 8шт", 800, 0.3);
        Product oilPaint = new Product("Масляная краска набор 6 туб", 3200, 1.5);
        Product sketchbook = new Product("Скетчбук А4", 600, 0.5);
        Product pencils = new Product("Набор графитных карандашей 12шт", 450, 0.2);
        
        Box paintsBox = new Box("Коробка с красками");
        paintsBox.Add(acrylicPaint);
        paintsBox.Add(oilPaint);
        
        Box toolsBox = new Box("Коробка с инструментами");
        toolsBox.Add(brushes);
        toolsBox.Add(pencils);
        
        Box mainOrder = new Box("Основной заказ");
        mainOrder.Add(canvas);
        mainOrder.Add(paintsBox);
        mainOrder.Add(toolsBox);
        mainOrder.Add(sketchbook);
        
        double totalProductPrice = canvas.Price + acrylicPaint.Price + brushes.Price + 
                                 oilPaint.Price + sketchbook.Price + pencils.Price;
        
        Console.WriteLine("Арт-материалы в корзине:");
        Console.WriteLine($"1. {canvas.Name} - {canvas.Price} руб.");
        Console.WriteLine($"2. {acrylicPaint.Name} - {acrylicPaint.Price} руб.");
        Console.WriteLine($"3. {brushes.Name} - {brushes.Price} руб.");
        Console.WriteLine($"4. {oilPaint.Name} - {oilPaint.Price} руб.");
        Console.WriteLine($"5. {sketchbook.Name} - {sketchbook.Price} руб.");
        Console.WriteLine($"6. {pencils.Name} - {pencils.Price} руб.");
        Console.WriteLine($"\nСтоимость товаров: {totalProductPrice} руб.");
        
        Console.WriteLine("\n=== Выбор доставки ===");
        Console.WriteLine("1. Стандартная доставка (2.5 руб/кг)");
        Console.WriteLine("2. Экспресс доставка (5 руб/кг + 100 руб)");
        Console.WriteLine("3. Самовывоз (бесплатно)");
        
        int deliveryChoice;
        while (true)
        {
            Console.Write("\nВведите номер (1-3): ");
            if (int.TryParse(Console.ReadLine(), out deliveryChoice) && deliveryChoice >= 1 && deliveryChoice <= 3)
                break;
            Console.WriteLine("Ошибка ввода. Попробуйте снова.");
        }
        
        TaxCalculator taxCalculator = new TaxCalculator();
        DeliveryCostCalculator deliveryCalculator;
        
        switch (deliveryChoice)
        {
            case 1:
                deliveryCalculator = new DeliveryCostCalculator(2.5, 0);
                Console.WriteLine("\nВыбрана: Стандартная доставка");
                break;
            case 2:
                deliveryCalculator = new DeliveryCostCalculator(5.0, 100);
                Console.WriteLine("\nВыбрана: Экспресс доставка");
                break;
            default:
                deliveryCalculator = new DeliveryCostCalculator(0, 0);
                Console.WriteLine("\nВыбрана: Самовывоз");
                break;
        }
        
        mainOrder.Accept(taxCalculator);
        mainOrder.Accept(deliveryCalculator);
        
        double taxAmount = taxCalculator.GetTotalTax();
        double deliveryCost = deliveryCalculator.GetTotalDeliveryCost();
        double totalAmount = totalProductPrice + taxAmount + deliveryCost;
        
        Console.WriteLine("\n=== Расчет ===");
        Console.WriteLine($"Стоимость товаров: {totalProductPrice:F2} руб.");
        Console.WriteLine($"Налог (20%): {taxAmount:F2} руб.");
        Console.WriteLine($"Доставка: {deliveryCost:F2} руб.");
        Console.WriteLine(new string('-', 40));
        Console.WriteLine($"ИТОГО: {totalAmount:F2} руб.");
    }
}