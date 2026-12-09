#:property PublishAot=false

using System;
using System.Collections.Generic;

// Задача. Графический редактор хранит точки, окружности и группы.
// Сделайте общий интерфейс перемещения и рисования. Группа передает
// операции каждой фигуре, даже если внутри есть еще одна группа.
//
// Запустите пример и предложите ученикам заранее вычислить координаты
// после смещения на (10, 10). Затем переместите только вложенную группу
// и проверьте, какие фигуры изменились. Рисование здесь показано выводом
// в консоль. Все фигуры в учебном примере образуют дерево без циклов.

var nested = new GraphicGroup(
    new Dot(100, 200),
    new Circle(500, 300, 10));

IGraphic scene = new GraphicGroup(
    new Dot(1, 2),
    new Circle(5, 3, 10),
    nested);

Console.WriteLine("До перемещения");
scene.Draw();

scene.Move(10, 10);

Console.WriteLine("\nПосле перемещения");
scene.Draw();

interface IGraphic
{
    void Move(int dx, int dy);
    void Draw();
}

class Dot : IGraphic
{
    protected int X { get; private set; }
    protected int Y { get; private set; }

    public Dot(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void Move(int dx, int dy)
    {
        X += dx;
        Y += dy;
    }

    public virtual void Draw() => Console.WriteLine($"Точка ({X}, {Y})");
}

sealed class Circle(int x, int y, int radius) : Dot(x, y)
{
    public override void Draw()
    {
        Console.WriteLine($"Окружность ({X}, {Y}), радиус {radius}");
    }
}

sealed class GraphicGroup(params IGraphic[] graphics) : IGraphic
{
    private readonly List<IGraphic> children = new(graphics);

    public void Add(IGraphic child) => children.Add(child);

    public bool Remove(IGraphic child) => children.Remove(child);

    public void Move(int dx, int dy)
    {
        foreach (IGraphic child in children)
        {
            child.Move(dx, dy);
        }
    }

    public void Draw()
    {
        foreach (IGraphic child in children)
        {
            child.Draw();
        }
    }
}
