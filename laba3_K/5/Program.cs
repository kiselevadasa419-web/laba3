using System;
using System.Collections.Generic;

public class ArtMaterial
{
    public string Name { get; set; }
    public string Category { get; set; }
    public decimal Price { get; set; }
    public int Popularity { get; set; }
    
    public ArtMaterial(string name, string category, decimal price, int popularity)
    {
        Name = name;
        Category = category;
        Price = price;
        Popularity = popularity;
    }
}

public interface CatalogIterator
{
    bool HasNext();
    ArtMaterial Next();
    List<ArtMaterial> Next(int count);
    void Reset();
    List<ArtMaterial> GetNext(int count);
}

public class CategoryIterator : CatalogIterator
{
    private List<ArtMaterial> catalog;
    private List<string> categories;
    private int currentCategoryIndex = 0;
    private int currentItemIndex = 0;
    private List<ArtMaterial> currentCategoryItems = new List<ArtMaterial>();
    
    public CategoryIterator(List<ArtMaterial> catalog)
    {
        this.catalog = catalog;
        this.categories = new List<string>();
        
        foreach (var item in catalog)
        {
            if (!categories.Contains(item.Category))
                categories.Add(item.Category);
        }
        
        categories.Sort();
        LoadCurrentCategoryItems();
    }
    
    private void LoadCurrentCategoryItems()
    {
        currentCategoryItems.Clear();
        currentItemIndex = 0;
        
        if (currentCategoryIndex < categories.Count)
        {
            string currentCategory = categories[currentCategoryIndex];
            foreach (var item in catalog)
            {
                if (item.Category == currentCategory)
                    currentCategoryItems.Add(item);
            }
        }
    }
    
    public bool HasNext()
    {
        if (currentCategoryIndex >= categories.Count)
            return false;
            
        if (currentItemIndex < currentCategoryItems.Count)
            return true;
            
        if (currentCategoryIndex < categories.Count - 1)
        {
            int nextCategoryIndex = currentCategoryIndex + 1;
            string nextCategory = categories[nextCategoryIndex];
            foreach (var item in catalog)
            {
                if (item.Category == nextCategory)
                    return true;
            }
        }
        
        return false;
    }
    
    public ArtMaterial Next()
    {
        if (currentCategoryIndex >= categories.Count)
            return null;
            
        if (currentItemIndex >= currentCategoryItems.Count)
        {
            currentCategoryIndex++;
            LoadCurrentCategoryItems();
            
            if (currentCategoryIndex >= categories.Count)
                return null;
                
            if (currentCategoryItems.Count == 0)
                return Next();
        }
        
        if (currentItemIndex < currentCategoryItems.Count)
            return currentCategoryItems[currentItemIndex++];
            
        return null;
    }
    
    public List<ArtMaterial> Next(int count)
    {
        List<ArtMaterial> result = new List<ArtMaterial>();
        
        for (int i = 0; i < count; i++)
        {
            if (HasNext())
            {
                result.Add(Next());
            }
            else
            {
                break;
            }
        }
        
        return result;
    }
    
    public void Reset()
    {
        currentCategoryIndex = 0;
        currentItemIndex = 0;
        LoadCurrentCategoryItems();
    }
    
    public List<ArtMaterial> GetNext(int count)
    {
        return Next(count);
    }
}

public class PriceIterator : CatalogIterator
{
    private List<ArtMaterial> catalog;
    private List<ArtMaterial> sortedCatalog;
    private int currentIndex = 0;
    
    public PriceIterator(List<ArtMaterial> catalog)
    {
        this.catalog = catalog;
        this.sortedCatalog = new List<ArtMaterial>(catalog);
        sortedCatalog.Sort((a, b) => a.Price.CompareTo(b.Price));
    }
    
    public bool HasNext()
    {
        return currentIndex < sortedCatalog.Count;
    }
    
    public ArtMaterial Next()
    {
        if (currentIndex < sortedCatalog.Count)
            return sortedCatalog[currentIndex++];
            
        return null;
    }
    
    public List<ArtMaterial> Next(int count)
    {
        List<ArtMaterial> result = new List<ArtMaterial>();
        
        for (int i = 0; i < count; i++)
        {
            if (HasNext())
            {
                result.Add(Next());
            }
            else
            {
                break;
            }
        }
        
        return result;
    }
    
    public void Reset()
    {
        currentIndex = 0;
    }
    
    public List<ArtMaterial> GetNext(int count)
    {
        return Next(count);
    }
}

public class PopularityIterator : CatalogIterator
{
    private List<ArtMaterial> catalog;
    private List<ArtMaterial> sortedCatalog;
    private int currentIndex = 0;
    
    public PopularityIterator(List<ArtMaterial> catalog)
    {
        this.catalog = catalog;
        this.sortedCatalog = new List<ArtMaterial>(catalog);
        sortedCatalog.Sort((a, b) => b.Popularity.CompareTo(a.Popularity));
    }
    
    public bool HasNext()
    {
        return currentIndex < sortedCatalog.Count;
    }
    
    public ArtMaterial Next()
    {
        if (currentIndex < sortedCatalog.Count)
            return sortedCatalog[currentIndex++];
            
        return null;
    }
    
    public List<ArtMaterial> Next(int count)
    {
        List<ArtMaterial> result = new List<ArtMaterial>();
        
        for (int i = 0; i < count; i++)
        {
            if (HasNext())
            {
                result.Add(Next());
            }
            else
            {
                break;
            }
        }
        
        return result;
    }
    
    public void Reset()
    {
        currentIndex = 0;
    }
    
    public List<ArtMaterial> GetNext(int count)
    {
        return Next(count);
    }
}

public class Catalog
{
    private List<ArtMaterial> items = new List<ArtMaterial>();
    private CatalogIterator currentIterator;
    
    public void AddItem(ArtMaterial item)
    {
        items.Add(item);
    }
    
    public void SetIterator(CatalogIterator iterator)
    {
        currentIterator = iterator;
    }
    
    public void PrintAll()
    {
        if (currentIterator == null)
        {
            Console.WriteLine("Итератор не выбран!");
            return;
        }
        
        currentIterator.Reset();
        int counter = 0;
        
        Console.WriteLine("\nОбход каталога:");
        Console.WriteLine(new string('-', 60));
        
        while (currentIterator.HasNext())
        {
            ArtMaterial item = currentIterator.Next();
            if (item != null)
            {
                Console.WriteLine($"{++counter}. {item.Name} | Категория: {item.Category} | Цена: {item.Price:C} | Популярность: {item.Popularity}");
            }
        }
        
        if (counter == 0)
        {
            Console.WriteLine("Нет товаров для отображения.");
        }
        
        Console.WriteLine(new string('-', 60));
    }
}

class Program
{
    static void Main(string[] args)
    {
        Catalog catalog = new Catalog();
        
        catalog.AddItem(new ArtMaterial("Акварель 'Белые ночи'", "Краски", 850, 95));
        catalog.AddItem(new ArtMaterial("Масляные краски 'Мастер-класс'", "Краски", 1200, 88));
        catalog.AddItem(new ArtMaterial("Холст на подрамнике 50x70", "Холсты", 650, 92));
        catalog.AddItem(new ArtMaterial("Кисти синтетика №5", "Кисти", 350, 85));
        catalog.AddItem(new ArtMaterial("Бумага для пастели А3", "Бумага", 280, 78));
        catalog.AddItem(new ArtMaterial("Графитные карандаши", "Карандаши", 150, 90));
        
        Console.WriteLine("Добро пожаловать в каталог арт материалов!");
        Console.WriteLine("Выберите способ обхода каталога:");
        Console.WriteLine("1 - По категориям");
        Console.WriteLine("2 - По цене (от дешевых к дорогим)");
        Console.WriteLine("3 - По популярности");
        Console.Write("\nВаш выбор: ");
        
        string choice = Console.ReadLine();
        
        switch (choice)
        {
            case "1":
                catalog.SetIterator(new CategoryIterator(GetCatalogItems()));
                break;
            case "2":
                catalog.SetIterator(new PriceIterator(GetCatalogItems()));
                break;
            case "3":
                catalog.SetIterator(new PopularityIterator(GetCatalogItems()));
                break;
            default:
                Console.WriteLine("Неверный выбор. Используется обход по категориям.");
                catalog.SetIterator(new CategoryIterator(GetCatalogItems()));
                break;
        }
        
        catalog.PrintAll();
        
        Console.WriteLine("\nОтвет на вопрос:");
        Console.WriteLine("Для обработки ситуации, когда в каталоге нет товаров, соответствующих определенному критерию:");
        Console.WriteLine("1. В методах HasNext() проверять наличие доступных элементов после применения фильтрации");
        Console.WriteLine("2. В методах Next() возвращать null или пустой список, если элементов нет");
        Console.WriteLine("3. В CategoryIterator - пропускать пустые категории при обходе");
        Console.WriteLine("4. Добавить валидацию при создании итератора для пустых коллекций");
        Console.WriteLine("5. В UI/клиентском коде проверять результат на null/пустоту перед использованием");
    }
    
    static List<ArtMaterial> GetCatalogItems()
    {
        return new List<ArtMaterial>
        {
            new ArtMaterial("Акварель 'Белые ночи'", "Краски", 850, 95),
            new ArtMaterial("Масляные краски 'Мастер-класс'", "Краски", 1200, 88),
            new ArtMaterial("Холст на подрамнике 50x70", "Холсты", 650, 92),
            new ArtMaterial("Кисти синтетика №5", "Кисти", 350, 85),
            new ArtMaterial("Бумага для пастели А3", "Бумага", 280, 78),
            new ArtMaterial("Графитные карандаши", "Карандаши", 150, 90)
        };
    }
}