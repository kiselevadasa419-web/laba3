using System;
using System.Collections.Generic;

public class Catalog
{
    private List<Product> _products = new List<Product>();
    
    public void AddProduct(Product product)
    {
        _products.Add(product);
    }
    
    public List<Product> GetProducts()
    {
        return _products;
    }
    
    public void DisplayByCategory(string category)
    {
        Console.WriteLine($"\nТовары в категории '{category}':");
        var iterator = new CategoryIterator(_products, category);
        
        if (!iterator.HasNext())
        {
            Console.WriteLine("Товары не найдены!");
            return;
        }
        
        int count = 1;
        while (iterator.HasNext())
        {
            var product = iterator.Next();
            if (product != null)
            {
                Console.WriteLine($"{count}. {product}");
                count++;
            }
        }
    }
    
    public void DisplayByPrice(bool ascending = true)
    {
        string order = ascending ? "дешевые" : "дорогие";
        Console.WriteLine($"\nТовары по цене (сначала {order}):");
        var iterator = new PriceIterator(_products, ascending);
        
        int count = 1;
        while (iterator.HasNext())
        {
            var product = iterator.Next();
            Console.WriteLine($"{count}. {product}");
            count++;
        }
    }
    
    public void DisplayByPopularity(bool ascending = true)
    {
        string order = ascending ? "непопулярные" : "популярные";
        Console.WriteLine($"\nТовары по популярности (сначала {order}):");
        var iterator = new PopularityIterator(_products, ascending);
        
        int count = 1;
        while (iterator.HasNext())
        {
            var product = iterator.Next();
            Console.WriteLine($"{count}. {product}");
            count++;
        }
    }
}