using System.Collections.Generic;
using System.Linq;

public class PriceIterator : ICatalogIterator
{
    private List<Product> _sortedProducts;
    private int _currentIndex;
    
    public PriceIterator(List<Product> products, bool ascending = true)
    {
        _sortedProducts = ascending 
            ? products.OrderBy(p => p.Price).ToList()
            : products.OrderByDescending(p => p.Price).ToList();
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