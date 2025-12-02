using System;

public class Product
{
    public string Name { get; set; }
    public string Category { get; set; }
    public decimal Price { get; set; }
    public int Popularity { get; set; }

    public Product(string name, string category, decimal price, int popularity)
    {
        Name = name;
        Category = category;
        Price = price;
        Popularity = popularity;
    }

    public override string ToString()
    {
        return $"{Name} ({Category}) - {Price:C}, популярность: {Popularity}/5";
    }
}