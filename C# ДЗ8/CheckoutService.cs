namespace Shop;

internal class CheckoutService
{
    private INotifier notifier;

    public CheckoutService(INotifier notifier)
    {
        this.notifier = notifier;
    }

    public void PlaceOrder(int number, string contact, decimal total)
    {
        Console.WriteLine($"Заказ №{number} на {total} грн оформлен");

        this.notifier.Send(contact,
            $"Ваш заказ №{number} на {total} грн принят. Спасибо за покупку!");

        Console.WriteLine($"Подтверждение отправлено: {this.notifier.Channel}");
    }
}