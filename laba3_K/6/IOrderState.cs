using System;

public interface IOrderState
{
    void ProcessOrder(Order order);
    string GetStatus();
}