public interface ICatalogIterator
{
    bool HasNext();
    Product Next();
    void Reset();
}