class Program
{
    public static void Main(string[] args)
    {
        // Inheritance
        Animal animal = new Animal();
        animal.MakeSound();

        Dog dog = new Dog();
        dog.MakeSound();

        Cat cat = new Cat();
        cat.MakeSound();

        Console.WriteLine();

        // Abstraction
        Circle circle = new Circle(7);
        Console.WriteLine("The area of the circle is: " + circle.GetArea());

        Rectangle rectangle = new Rectangle(10, 15);
        Console.WriteLine("The area of the rectangle is: " + rectangle.GetArea());

        Console.WriteLine();

        // Interfaces
        Car car = new Car();
        car.Move();

        Bicycle bicycle = new Bicycle();
        bicycle.Move();
    }
}