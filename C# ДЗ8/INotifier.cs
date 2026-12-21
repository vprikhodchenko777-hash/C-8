namespace Shop;

internal interface INotifier
{
    string Channel { get; }

    void Send(string recipient, string text);
}