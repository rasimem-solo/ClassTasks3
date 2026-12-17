class Triangle : Shape
{
    public double A;
    public double B;
    public double C;
    public double Height;

    public Triangle(double a, double b, double c, double height) : base("Triangle")
    {
        A = a;
        B = b;
        C = c;
        Height = height;
    }

    public override double GetArea()
    {
        return A * Height / 2;
    }

    public override double GetPerimeter()
    {
        return A + B + C;
    }
}
