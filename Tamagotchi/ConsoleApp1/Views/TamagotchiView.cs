using ConsoleApp1.Models;
using ConsoleApp1.Services;

namespace ConsoleApp1.Views;

public class TamagotchiView
{
    private readonly PokeApiService _apiService = new();
    private readonly List<Mascote> _meusMascotes = new();
    private readonly List<string> _especiesDisponiveis = new() { "pikachu", "bulbasaur", "charmander", "squirtle", "mew" };

    private readonly Dictionary<string, string> _traducaoTipos = new() {
        { "electric", "Elétrico" }, { "grass", "Planta" }, { "poison", "Venenoso" },
        { "fire", "Fogo" }, { "water", "Água" }, { "psychic", "Psíquico" }, { "flying", "Voador" }
    };

    private readonly Dictionary<string, string> _traducaoHabilidades = new() {
        { "static", "Estático" }, { "lightning-rod", "Para-raios" }, { "overgrow", "Supercrescimento" },
        { "chlorophyll", "Clorofila" }, { "blaze", "Chama" }, { "solar-power", "Poder Solar" },
        { "torrent", "Torrente" }, { "rain-dish", "Prato de Chuva" }, { "synchronize", "Sincronia" }
    };

    public void ExibirBoasVindas()
    {
       
        Console.WriteLine(@"
########    ###    ##     ##    ###     ######   #######  ########  ######## ##    ## ##
   ##      ## ##   ###   ###   ## ##   ##    ## ##     ##    ##     ##       ##    ## ##
   ##     ##   ##  #### ####  ##   ##  ##       ##     ##    ##     ##       ##    ## ##
   ##    ##     ## ## ### ## ##     ## ##  #### ##     ##    ##     ##       ######## ##
   ##    ######### ##     ## ######### ##    ## ##     ##    ##     ##       ##    ## ##
   ##    ##     ## ##     ## ##     ## ##    ## ##     ##    ##     ##       ##    ## ## 
   ##    ##     ## ##     ## ##     ##  ######   #######     ##     ######## ##    ## ##
");
        Console.WriteLine("=================================================");
        Console.WriteLine("      BEM-VINDO AO ADOTE UM TAMAGOTCHI!          ");
        Console.WriteLine("=================================================");
        Console.Write("Qual é o seu nome, treinador(a)? ");
        string nome = Console.ReadLine() ?? "Treinador";
        Console.WriteLine($"\nOlá {nome}! Prepare-se para encontrar seu novo amigo.");
    }

    public async Task MenuPrincipal()
    {
        bool sair = false;
        while (!sair)
        {
            Console.WriteLine("\n---------- MENU PRINCIPAL ----------");
            Console.WriteLine("1 - Adoção de Mascotes");
            Console.WriteLine("2 - Ver Mascotes Adotados");
            Console.WriteLine("3 - Escolher mascote para interagir");
            Console.WriteLine("4 - Sair do Jogo");
            Console.Write("Escolha uma opção: ");

            switch (Console.ReadLine())
            {
                case "1": await MenuAdocao(); break;
                case "2": ExibirAdotados(); break;
                case "3": EscolherMascoteParaInteragir(); break;
                case "4": sair = true; break;
                default: Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Opção inválida, tente novamente!");
                    Console.ResetColor();
                    break;
            }
        }
    }

    public async Task MenuAdocao()
    {

        bool escolhaValida = false;

        while (!escolhaValida)
        {
            Console.WriteLine("\n--- ESPÉCIES DISPONÍVEIS ---");
            for (int i = 0; i < _especiesDisponiveis.Count; i++)
            {
                Console.WriteLine($"{i + 1} - {_especiesDisponiveis[i].ToUpper()}");
            }
            Console.Write("\nEscolha o número de um Pokémon para ver detalhes: ");

            var input = Console.ReadLine();

            if (input == "0")
            {
                break;
            }


            if (int.TryParse(input, out int escolha) &&
                escolha > 0 &&
                escolha <= _especiesDisponiveis.Count)
            {
                escolhaValida = true;

                try
                {
                    string nomeSelecionado = _especiesDisponiveis[escolha - 1];

                    var mascote = await _apiService.ObterDetalhesDoMascote(nomeSelecionado);


                    if (mascote != null)
                    {
                        var random = new Random();

                        mascote.Fome = random.Next(0, 11);
                        mascote.Humor = random.Next(0, 11);
                        mascote.Energia = random.Next(0, 11);

                        ExibirFichaTecnica(mascote);

                        Console.Write($"\nDeseja adotar {mascote.Name.ToUpper()}? (S/N): ");
                        var resposta = Console.ReadLine()?.Trim().ToUpper();

                        switch (resposta)
                        {
                            case "S":
                                _meusMascotes.Add(mascote);
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine($"\nParabéns! {mascote.Name.ToUpper()} foi adotado com sucesso!");
                                Console.ResetColor();
                                break;

                            case "N":
                                Console.WriteLine("Tudo bem! Escolha outro mascote quando quiser.");
                                break;

                            default:
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Opção inválida, tente novamente!");
                                Console.ResetColor();
                                break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ocorreu um problema técnico ao contactar a API.");
                    Console.WriteLine(ex.ToString());
                    Console.ResetColor();
                }
            }
        }
    }

    public void ExibirFichaTecnica(Mascote m)
    {
        Console.WriteLine("\n------------------------------------");
        Console.WriteLine($"FICHA TÉCNICA: {m.Name?.ToUpper()}");

        if (m.Tipos != null && m.Tipos.Any())
        {
            var tipos = m.Tipos
                .Select(t => _traducaoTipos.GetValueOrDefault(t, t));

            Console.WriteLine($"Tipo(s): {string.Join(", ", tipos)}");
        }
        else
        {
            Console.WriteLine("Tipo(s): desconhecido");
        }

        Console.WriteLine("Habilidades:");

        if (m.Habilidades != null && m.Habilidades.Any())
        {
            foreach (var hab in m.Habilidades)
            {
                var nomeHab = _traducaoHabilidades.GetValueOrDefault(hab, hab);
                Console.WriteLine($"  - {nomeHab}");
            }
        }
        else
        {
            Console.WriteLine("  - Nenhuma habilidade encontrada");
        }

        Console.WriteLine("------------------------------------");
    }

    public void ExibirAdotados()
    {
        Console.WriteLine("\n--- MEUS MASCOTES ADOTADOS ---");
        if (_meusMascotes.Count == 0)
        {
            Console.WriteLine("Você ainda não adotou nenhum mascote.");
        }
        else
        {
            _meusMascotes.ForEach(m => Console.WriteLine($"- {m.Name.ToUpper()}"));
        }
        Console.WriteLine("------------------------------");
    }

    public void Alimentar(Mascote m)
    {
        m.Fome = Math.Min(10, m.Fome + 1);

        Console.WriteLine($"{m.Name} foi alimentado!");
    }

    public void Brincar(Mascote m)
    {
        m.Humor = Math.Min(10, m.Humor + 1);

        m.Energia = Math.Max(0, m.Energia - 1);
        m.Fome = Math.Max(0, m.Fome - 1);

        Console.WriteLine($"{m.Name} está mais feliz!");
    }
    public void Dormir(Mascote m)
    {
        m.Energia = Math.Min(10, m.Energia + 1);
        m.Fome = Math.Max(0, m.Fome - 1);

        Console.WriteLine($"{m.Name} descansou!");
    }

    public void ExibirStatus(Mascote m)
    {
        Console.WriteLine($"\nStatus de {m.Name.ToUpper()}");
        Console.WriteLine($"Fome: {m.Fome}/10");
        Console.WriteLine($"Humor: {m.Humor}/10");
        Console.WriteLine($"Energia: {m.Energia}/10");
    }

    public void MenuInteracao(Mascote mascote)
    {
        string opcao;

        do
        {
            ExibirStatus(mascote);

            Console.WriteLine("\n1 - Alimentar");
            Console.WriteLine("2 - Brincar");
            Console.WriteLine("3 - Dormir");
            Console.WriteLine("0 - Voltar");

            opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1": Alimentar(mascote); break;
                case "2": Brincar(mascote); break;
                case "3": Dormir(mascote); break;
            }

        } while (opcao != "0");
    }

    public void EscolherMascoteParaInteragir()
    {
        if (_meusMascotes.Count == 0)
        {
            Console.WriteLine("Você não tem mascotes.");
            return;
        }

        for (int i = 0; i < _meusMascotes.Count; i++)
        {
            Console.WriteLine($"{i + 1} - {_meusMascotes[i].Name}");
        }

        Console.Write("Escolha: ");
        var input = Console.ReadLine();

        if (int.TryParse(input, out int escolha) &&
            escolha > 0 &&
            escolha <= _meusMascotes.Count)
        {
            var mascote = _meusMascotes[escolha - 1];
            MenuInteracao(mascote);
        }
    }
}