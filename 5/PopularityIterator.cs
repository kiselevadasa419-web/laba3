using System.Collections.Generic;
using System.Linq;

public class PopularityIterator : ICatalogIterator
{
    private List<Product> _sortedProducts;
    private int _currentIndex;
    
    public PopularityIterator(List<Product> products, bool ascending = true)
    {
        _sortedProducts = ascending 
            ? products.OrderBy(p => p.Popularity).ToList()
            : products.OrderByDescending(p => p.Popularity).ToList();
        Reset();
    }
    
    public bool HasNext()
    {
        return _currentIndex < _sortedProducts.Count;
    }
    
    public Product Next()
    {
        if (_currentIndex < _sortedProducts.Count)
        {
            return _sortedProducts[_currentIndex++];
        }
        return null;
    }
    
    public void Reset()
    {
        _currentIndex = 0;
    }
}