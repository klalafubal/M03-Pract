//1
public class OrderItem 
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Count { get; set; }
    public decimal TotalItemPrice => Price * Count;
}
public class Order
{
    public List<OrderItem> Items { get; set; } = new();
    public int TotalCount => Items.Count;
    decimal TotalOrderPriceWS => Items.Sum(x => x.TotalItemPrice);
    public IPayment PaymentMethod { get; set; }
    public IDelivery DeliveryMethod { get; set; }

    public void AddItem(OrderItem item)
    {
        Items.Add(item);
        Console.WriteLine($"Товар '{item.Name}' в количестве {item.Count} шт. добавлен в корзину.");
    }

    public decimal CalculateTotalPrice(DiscountCalculator calculator) {return calculator.Calculate(TotalOrderPriceWS);}

    public void ProcessOrder(decimal finalPrice, INotification notifier)
    {
        PaymentMethod.ProcessPayment(finalPrice);
        DeliveryMethod.DeliverOrder(this);
        notifier.SendNotification("Заказ оформлен ");
    }
}
//2
public interface IPayment
{
    void ProcessPayment(decimal amount);
}
public class CreditCardPayment : IPayment
{
    public void ProcessPayment(decimal amount) { Console.WriteLine($"Оплачено {amount:C} картой."); }
}
public class PayPalPayment : IPayment
{
    public void ProcessPayment(decimal amount) { Console.WriteLine($"Оплачено {amount:C} через PayPal."); }
}
public class BankTransferPayment : IPayment
{
    public void ProcessPayment(decimal amount) { Console.WriteLine($"Оплачено {amount:C} банковским переводом."); }
}
//3
public interface IDelivery
{
    void DeliverOrder(Order order);
}
public class CourierDelivery : IDelivery
{
    public void DeliverOrder(Order order) { Console.WriteLine("Заказ передан курьеру для доставки на дом."); }
}
public class PostDelivery : IDelivery
{
    public void DeliverOrder(Order order) { Console.WriteLine("Заказ отправлен почтовой службой."); }
}
public class PickUpPointDelivery : IDelivery
{
    public void DeliverOrder(Order order) { Console.WriteLine("Заказ доставлен в пункт выдачи."); }
}
//4
public interface INotification
{
    void SendNotification(string message);
}
public class EmailNotification : INotification
{
    public void SendNotification(string message) { Console.WriteLine($"Email: {message}"); }        
}
public class SmsNotification : INotification
{
    public void SendNotification(string message) { Console.WriteLine($"SMS: {message}"); }
}

//5
public interface IDiscountRule
{
    decimal ApplyDiscount(decimal currentTotal);
}
public class ProcDiscount : IDiscountRule
{
    private decimal Procent;
    public ProcDiscount(decimal procent) { Procent = procent; }
    public decimal ApplyDiscount(decimal currentTotal)
    {
        currentTotal = currentTotal - (currentTotal * (Procent / 100));
        return currentTotal;
    }
}

public class DiscountCalculator
{
    private List<IDiscountRule> rules=new();

    public void AddRule(IDiscountRule rule) { rules.Add(rule); }

    public decimal Calculate(decimal total)
    {
        foreach (var Rule in rules)
        {
            total = Rule.ApplyDiscount(total);
        }
        return total;
    }
}
//6
class Program
{
    static void Main()
    {
        Order myOrder = new Order();

        myOrder.AddItem(new OrderItem { Name = "Стул", Price = 5000, Count = 4 });
        myOrder.AddItem(new OrderItem { Name = "стол", Price = 10000, Count = 1 });

        myOrder.PaymentMethod = new CreditCardPayment();
        myOrder.DeliveryMethod = new CourierDelivery();

        var discountCalculator = new DiscountCalculator();
        discountCalculator.AddRule(new ProcDiscount(20));

        decimal total = myOrder.CalculateTotalPrice(discountCalculator);

        Console.WriteLine($"Итого к оплате: {total}");

        INotification smsService = new SmsNotification();
        myOrder.ProcessOrder(total, smsService);
    }
}