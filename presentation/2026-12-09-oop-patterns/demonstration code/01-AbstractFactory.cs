#:property PublishAot=false

using System;

// Задача. Окно настроек должно показывать кнопку и флажок в стиле
// выбранной системы. Поддержите Windows и Mac. Окно должно принимать
// любую фабрику через общий интерфейс, без проверок названия системы.
//
// Порядок показа. Сначала соберите окно с фабрикой Windows.
// Затем подключите фабрику Mac. Какие элементы изменятся?

var windows = new SettingsWindow(new WindowsFactory());
windows.Show();

Console.WriteLine();

var mac = new SettingsWindow(new MacFactory());
mac.Show();

interface IButton
{
    void Paint();
}

interface ICheckbox
{
    void Paint();
}

interface IGuiFactory
{
    IButton CreateButton();
    ICheckbox CreateCheckbox();
}

sealed class SettingsWindow(IGuiFactory factory)
{
    public void Show()
    {
        IButton button = factory.CreateButton();
        ICheckbox checkbox = factory.CreateCheckbox();
        button.Paint();
        checkbox.Paint();
    }
}

sealed class WindowsFactory : IGuiFactory
{
    public IButton CreateButton() => new WindowsButton();
    public ICheckbox CreateCheckbox() => new WindowsCheckbox();
}

sealed class MacFactory : IGuiFactory
{
    public IButton CreateButton() => new MacButton();
    public ICheckbox CreateCheckbox() => new MacCheckbox();
}

sealed class WindowsButton : IButton
{
    public void Paint() => Console.WriteLine("Кнопка Windows");
}

sealed class WindowsCheckbox : ICheckbox
{
    public void Paint() => Console.WriteLine("Флажок Windows");
}

sealed class MacButton : IButton
{
    public void Paint() => Console.WriteLine("Кнопка Mac");
}

sealed class MacCheckbox : ICheckbox
{
    public void Paint() => Console.WriteLine("Флажок Mac");
}
