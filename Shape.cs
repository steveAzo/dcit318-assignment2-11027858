using System;

public abstract class Shape
{
    public abstract double GetArea();

}

class Circle : Shape
{
    int radius;

    public Circle(int radius)
    {
        this.radius = radius;
    }
    public override double GetArea()
    {
        return Math.PI * (radius * radius);
    }
}

class Rectangle : Shape
{
    int length;
    int breadth;

    public Rectangle(int length, int breadth)
    {
        this.length = length;
        this.breadth = breadth;
    }

    public override double GetArea()
    {
        return length * breadth;
    }
}