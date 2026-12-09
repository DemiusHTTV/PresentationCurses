#:property PublishAot=false

using System;

// Задача. В редакторе фигур нужно дублировать выбранный прямоугольник.
// Исходные размеры 10 × 20. Создайте отдельную фигуру тех же размеров.
// После изменения ширины копии до 15 исходник должен остаться 10 × 20.
//
// Порядок показа. Спросите, получится ли независимая фигура, если
// просто присвоить ссылку второй переменной. Затем покажите Clone.

Shape original = new Rectangle { Width = 10, Height = 20 };
Shape copy = original.Clone();

Console.WriteLine($"Исходный: {original}");
Console.WriteLine($"Копия: {copy}");

copy.Width = 15;

Console.WriteLine("\nПосле изменения ширины копии");
Console.WriteLine($"Исходный: {original}");
Console.WriteLine($"Копия: {copy}");
Console.WriteLine($"Тот же объект: {ReferenceEquals(original, copy)}");

abstract class Shape
{
    public abstract int Width { get; set; }
    public abstract Shape Clone();
}

sealed class Rectangle : Shape
{
    public override int Width { get; set; }
    public int Height { get; init; }

    public override Shape Clone() => new Rectangle { Width = Width, Height = Height };

    public override string ToString() => $"{Width} × {Height}";
}
