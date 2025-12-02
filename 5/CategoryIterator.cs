using System.Collections.Generic;

public class CategoryIterator : ICatalogIterator
{
    private List<Product> _products;
    private string _category;
    private int _currentIndex;
    
    public CategoryIterator(List<Product> products, string category)
    {
        _products = products;
        _category = category;
        Reset();
    }
    
    public bool HasNext()
    {
        for (int i = _currentIndex; i < _products.Count; i++)
        {
            if (_products[i].Category == _category)
                return true;
        }
        return false;
    }
    
    public Product Next()
    {
        while (_currentIndex < _products.Count)
        {
            var product = _products[_currentIndex];
            _currentIndex++;
            
            if (product.Category == _category)
                return product;
        }
        return null;
    }
    
    public void Reset()
    {
        _currentIndex = 0;
    }
}