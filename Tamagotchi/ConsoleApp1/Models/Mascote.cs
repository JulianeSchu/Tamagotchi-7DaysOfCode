using System.Text.Json.Serialization;

namespace ConsoleApp1.Models;

public class Mascote
{
    public string Name { get; set; }
    public List<string> Tipos { get; set; }
    public List<string> Habilidades { get; set; }

    public int Fome { get; set; }
    public int Humor { get; set; }
    public int Energia { get; set; }
}