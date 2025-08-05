public interface IMovable
{
    void Move();
}

class Bicycle : IMovable
{
    public void Move()
    {
        Console.WriteLine("Bicycle is moving");
    }
}

class Car : IMovable
{
    public void Move()
    {
        Console.WriteLine("Car is moving!");
    }
}