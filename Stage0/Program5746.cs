partial class Program
{
    private static void Main(string[] args)
    {
        Welcome5746();
        Welcome3274();
        Console.ReadKey();
    }

    private static void Welcome5746()
    {
        Console.WriteLine("Enter your name: ");
        string? name = Console.ReadLine();
        Console.WriteLine(name + " ,welcome to my first console application");
    }
    static partial void Welcome3274();
}