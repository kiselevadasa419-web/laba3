public class Order
{
    private PaymentStrategy _payment;

    public void SetPayment(PaymentStrategy payment)
    {
        _payment = payment;
    }

    public void ProcessOrder(decimal amount)
    {
        _payment.Pay(amount);
    }
}