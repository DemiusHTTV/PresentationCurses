#:property PublishAot=false

using System;

// Самостоятельный пример. Клиент знает интерфейс ITarget.
// Готовый сервис понимает другой запрос. Подключите его через Adapter.

var service = new Adaptee();
ITarget target = new Adapter(service);

Console.WriteLine(target.GetRequest());

interface ITarget
{
    string GetRequest();
}

sealed class Adaptee
{
    public string GetSpecificRequest() => "Specific request.";
}

sealed class Adapter(Adaptee service) : ITarget
{
    public string GetRequest() => $"This is '{service.GetSpecificRequest()}'";
}
