#:property PublishAot=false

using System;
using System.Collections.Generic;

// Задача. На карте леса нужно нарисовать две ели и сосну. Название
// и цвет одинаковы для всех деревьев одного типа, координаты у каждого
// свои. Создавайте один объект типа на пару «название и цвет».
//
// Порядок показа. Спросите, сколько позиций и сколько объектов типа
// будет после посадки трех деревьев. Проверьте, что обе ели ссылаются
// на один объект типа. Координаты выбраны для демонстрации.

var types = new TreeTypeFactory();
Tree[] forest =
[
    new Tree(1, 2, types.Get("Ель", "темно-зеленый")),
    new Tree(4, 3, types.Get("Сосна", "зеленый")),
    new Tree(6, 2, types.Get("Ель", "темно-зеленый"))
];

foreach (Tree tree in forest)
{
    tree.Draw();
}

Console.WriteLine($"Позиций: {forest.Length}");
Console.WriteLine($"Объектов типа: {types.Count}");
Console.WriteLine($"Один объект типа для обеих елей: {ReferenceEquals(forest[0].Type, forest[2].Type)}");

sealed record TreeType(string Name, string Color);

sealed class TreeTypeFactory
{
    private readonly Dictionary<(string Name, string Color), TreeType> types = new();

    public int Count => types.Count;

    public TreeType Get(string name, string color)
    {
        var key = (name, color);
        if (!types.TryGetValue(key, out TreeType? type))
        {
            type = new TreeType(name, color);
            types.Add(key, type);
        }

        return type;
    }
}

sealed record Tree(int X, int Y, TreeType Type)
{
    public void Draw() => Console.WriteLine($"{Type.Name} в точке ({X}, {Y}), цвет: {Type.Color}");
}
