class Circle
{
    public const double PI = 3.14;
}
class Program
{
    static void Main()
    {
        double radius = 5;
        double area = Circle.PI * radius * radius;
        double perimeter = 2 * Circle.PI * radius;
        Console.WriteLine($"Area: {area}, Perimeter: {perimeter}");
    }
}
