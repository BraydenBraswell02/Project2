class Program
{

    public static void Main(string[] args)
    {
        Shape[] shapeArray = {
            new Rectangle(0, 0, 10, 10),
            new Rectangle(0, 0, 2, 5),
            new Circle(0, 0, 15),
            new Circle(0, 0, 2),
            new Triangle(0, 0, 10, 10),
            new Triangle(0, 0, 3, 5),
        };

        for (int i = 0; i < shapeArray.Length; i++)
        {
            if (shapeArray[i] is Rectangle)
            {
                Console.Write("Rectangle: ");
            }
            else if (shapeArray[i] is Circle)
            {
                Console.Write("Circle: ");
            }
            else if (shapeArray[i] is Triangle)
            {
                Console.Write("Triangle: ");
            }

            Console.WriteLine(shapeArray[i].GetArea());
        }
    }
}

abstract class Shape
{
    public int X { get; set; }
    public int Y { get; set; }

    public Shape(int x, int y)
    {
        X = x;
        Y = y;
    }

    public abstract double GetArea();
}

class Rectangle : Shape
{

    public int Width { get; set; }
    public int Height { get; set; }

    public Rectangle(int x, int y, int width, int height) : base(x, y)
    {
        Width = width;
        Height = height;
    }

    
    public override double GetArea() { return Width * Height; }
}

class Circle : Shape
{

    public int Radius { get; set; }

    public Circle(int x, int y, int radius) : base(x, y)
    {
        Radius = radius;
    }

    public override double GetArea() { return Math.PI * Radius * Radius; }
}

class Triangle : Shape
{

    public int Base { get; set; }
    public int Height { get; set; }

    public Triangle(int x, int y, int base_, int height) : base(x, y)
    {
        Base = base_;
        Height = height;
    }

    public override double GetArea() { return Base * Height / 2F; }
}