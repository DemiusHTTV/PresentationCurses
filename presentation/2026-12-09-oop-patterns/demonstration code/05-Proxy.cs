#:property PublishAot=false

using System;

// Задача. Галерея хранит имя файла. Изображение нужно загружать
// только при первом показе. При повторном показе используйте уже
// загруженное изображение. Оба объекта поддерживают один интерфейс.
//
// Порядок показа. Спросите, где в выводе появится строка «Загрузка»,
// если дважды показать картинку. Вывод в консоль изображает чтение
// файла и показ, поэтому для запуска не нужен сам файл.

IImage image = new ImageProxy("forest.png");
Console.WriteLine("Галерея открыта");

Console.WriteLine("\nПервый запрос");
image.Display();

Console.WriteLine("\nВторой запрос");
image.Display();

interface IImage
{
    void Display();
}

sealed class RealImage : IImage
{
    private readonly string fileName;

    public RealImage(string fileName)
    {
        this.fileName = fileName;
        Console.WriteLine($"Загрузка: {fileName}");
    }

    public void Display() => Console.WriteLine($"Показ: {fileName}");
}

sealed class ImageProxy(string fileName) : IImage
{
    private RealImage? image;

    public void Display()
    {
        image ??= new RealImage(fileName);
        image.Display();
    }
}
