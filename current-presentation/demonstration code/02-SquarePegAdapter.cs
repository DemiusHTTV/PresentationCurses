#:property PublishAot=false

using System;

// Самостоятельный пример. Круглое отверстие умеет проверять RoundPeg.
// Подключите квадратный колышек через адаптер и предскажите результат.

var hole = new RoundHole(5);
Console.WriteLine($"Круглый, радиус 5: {hole.Fits(new RoundPeg(5))}");

var small = new SquarePeg(5);
var large = new SquarePeg(10);
// hole.Fits(small); // Несовместимые типы: ожидается RoundPeg.
Console.WriteLine($"Квадратный, сторона 5: {hole.Fits(new SquarePegAdapter(small))}");
Console.WriteLine($"Квадратный, сторона 10: {hole.Fits(new SquarePegAdapter(large))}");

sealed class RoundHole(double radius)
{
    public bool Fits(RoundPeg peg) => radius >= peg.GetRadius();
}

class RoundPeg(double radius)
{
    public virtual double GetRadius() => radius;
}

sealed class SquarePeg(double width)
{
    public double GetWidth() => width;
}

sealed class SquarePegAdapter(SquarePeg peg) : RoundPeg(0)
{
    public override double GetRadius() => peg.GetWidth() * Math.Sqrt(2) / 2;
}
