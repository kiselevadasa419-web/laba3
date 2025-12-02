using System;
using System.Collections.Generic;

public class Order
{
    private string _status;
    private List<IObserver> _observers = new List<IObserver>();

    public Order()
    {
        _status = "Оформлен";
    }

    public void AddObserver(IObserver observer)
    {
        _observers.Add(observer);
    }

    public void RemoveObserver(IObserver observer)
    {
        _observers.Remove(observer);
    }

    private void NotifyObservers()
    {
        foreach (var observer in _observers)
        {
            observer.Update(_status);
        }
    }

    public void SetStatus(string newStatus)
    {
        _status = newStatus;
        NotifyObservers();
    }
}