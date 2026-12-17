class Circle : Shape
{
    public double Radius;

    public Circle(double radius) : base("Circle")
    {
        Radius = radius;
    }

    public override double GetArea()
    {
        return 3.14 * Radius * Radius;
    }

    public override double GetPerimeter()
    {
        return 2 * 3.14 * Radius;
    }
}
