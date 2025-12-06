using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Decorator Pattern Demo ===");
        DecoratorDemo();
        Console.WriteLine();
        Console.WriteLine("=== Facade Pattern Demo ===");
        FacadeDemo();

        Console.WriteLine();
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    static void DecoratorDemo()
    {
        IBeverage beverage = new Coffee();
        Console.WriteLine($"{beverage.GetDescription()} : {beverage.GetCost()}");

        beverage = new MilkDecorator(beverage);
        Console.WriteLine($"{beverage.GetDescription()} : {beverage.GetCost()}");

        beverage = new SugarDecorator(beverage);
        Console.WriteLine($"{beverage.GetDescription()} : {beverage.GetCost()}");

        beverage = new ChocolateDecorator(beverage);
        Console.WriteLine($"{beverage.GetDescription()} : {beverage.GetCost()}");

        beverage = new VanillaDecorator(beverage);
        beverage = new CinnamonDecorator(beverage);
        Console.WriteLine($"{beverage.GetDescription()} : {beverage.GetCost()}");
    }

    static void FacadeDemo()
    {
        AudioSystem audio = new AudioSystem();
        VideoProjector projector = new VideoProjector();
        LightingSystem lighting = new LightingSystem();

        HomeTheaterFacade homeTheater = new HomeTheaterFacade(audio, projector, lighting);

        homeTheater.WatchMovie();
        Console.WriteLine();
        homeTheater.EndMovie();
    }
}
