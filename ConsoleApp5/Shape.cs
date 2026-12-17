abstract class Shape
{
    public string Name;

    public Shape(string name)
    {
        Name = name;
    }

    public abstract double GetArea();
    public abstract double GetPerimeter();
}
