Console.WriteLine("1 - Circle");
Console.WriteLine("2 - Rectangle");
Console.WriteLine("3 - Triangle");
Console.Write("Choose a shape: ");
string? choice = Console.ReadLine();

Shape shape;

if (choice == "1")
{
    Console.Write("Radius: ");
    double radius = Convert.ToDouble(Console.ReadLine());

    shape = new Circle(radius);
}
else if (choice == "2")
{
    Console.Write("Width: ");
    double width = Convert.ToDouble(Console.ReadLine());

    Console.Write("Height: ");
    double height = Convert.ToDouble(Console.ReadLine());

    shape = new Rectangle(width, height);
}
else if (choice == "3")
{
    Console.Write("Side A: ");
    double a = Convert.ToDouble(Console.ReadLine());

    Console.Write("Side B: ");
    double b = Convert.ToDouble(Console.ReadLine());

    Console.Write("Side C: ");
    double c = Convert.ToDouble(Console.ReadLine());

    Console.Write("Height to side A: ");
    double height = Convert.ToDouble(Console.ReadLine());

    shape = new Triangle(a, b, c, height);
}
else
{
    Console.WriteLine("Wrong choice!");
    return;
}

Console.WriteLine();
Console.WriteLine(shape.Name);
Console.WriteLine($"Area: {shape.GetArea():F2}");
Console.WriteLine($"Perimeter: {shape.GetPerimeter():F2}");
