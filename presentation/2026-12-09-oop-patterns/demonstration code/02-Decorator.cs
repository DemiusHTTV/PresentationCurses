#:property PublishAot=false

using System;

// Задача. Магазин отправляет письмо, когда заказ готов. Для части
// клиентов нужна еще и SMS. Добавьте этот канал с помощью обертки,
// сохранив существующий почтовый уведомитель и его интерфейс.
//
// Порядок показа. Запустите сначала только почтового уведомителя.
// Затем оберните его в SmsDecorator. Сколько сообщений теперь уйдет
// за один вызов Send? Консоль здесь изображает оба канала доставки.

const string message = "Ваш заказ готов!";

INotifier notifier = new EmailNotifier();
Console.WriteLine("Только почта");
notifier.Send(message);

Console.WriteLine("\nПочта и SMS");
notifier = new SmsDecorator(notifier);
notifier.Send(message);

interface INotifier
{
    void Send(string message);
}

sealed class EmailNotifier : INotifier
{
    public void Send(string message) => Console.WriteLine($"Письмо: {message}");
}

sealed class SmsDecorator(INotifier inner) : INotifier
{
    public void Send(string message)
    {
        inner.Send(message);
        Console.WriteLine($"SMS: {message}");
    }
}
