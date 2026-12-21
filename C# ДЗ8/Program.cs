using Shop;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Console.Write("1 — Email, 2 — SMS: ");
int.TryParse(Console.ReadLine(), out int choice);

INotifier? notifier = choice switch
{
    1 => new EmailNotifier(),
    2 => new SmsNotifier(),
    _ => null
};

if (notifier is null)
{
    Console.WriteLine("Неизвестный способ подтверждения");
}
else
{
    Console.Write("Введите email или телефон: ");
    string contact = (Console.ReadLine() ?? "").Trim();

    if (contact == "")
    {
        Console.WriteLine("Контакт не может быть пустым");
    }
    else
    {
        CheckoutService service = new CheckoutService(notifier);
        service.PlaceOrder(1042, contact, 3500);
    }
}

Console.WriteLine();

Review[] reviews =
{
    new Review("Елена", 5, 12),
    new Review("Андрей", 3, 30),
    new Review("Ирина", 4, 12),
    new Review("Максим", 1, 2)
};

Array.Sort(reviews);

Console.WriteLine("Самые полезные отзывы:");

for (int i = 0; i < reviews.Length; i++)
{
    Console.WriteLine($"{i + 1}. {reviews[i]}");
}

/*

    1. Потому что члены интерфейса публичные по умолчанию,
       а при обычной реализации в классе нужно указать public.

    2. Потому что мы реализуем метод интерфейса,
       а не переопределяем метод родительского класса.

    3. Чтобы класс мог работать с любым способом
       отправки уведомлений.

    4. Ничего. Нужно создать ViberNotifier,
       реализовать INotifier и добавить выбор в Program.cs.

    5. Чтобы Array.Sort знал, по какому правилу
       сравнивать и сортировать отзывы.

    6. Чтобы сортировка происходила по убыванию,
       от большего количества лайков к меньшему.
*/