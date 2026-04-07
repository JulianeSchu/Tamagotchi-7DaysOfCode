using ConsoleApp1.Views;

namespace ConsoleApp1.Controller;

public class TamagotchiController
{
    private TamagotchiView view;

    public TamagotchiController()
    {
        view = new TamagotchiView();
    }

    public async Task Jogar()
    {
        view.ExibirBoasVindas();
        await view.MenuPrincipal();
    }
}