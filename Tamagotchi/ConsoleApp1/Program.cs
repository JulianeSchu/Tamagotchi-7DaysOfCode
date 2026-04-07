using ConsoleApp1.Controller;
using ConsoleApp1.Views;

class Program
{
    static async Task Main(string[] args)
    {
        var controller = new TamagotchiController();
        await controller.Jogar();
    }
}