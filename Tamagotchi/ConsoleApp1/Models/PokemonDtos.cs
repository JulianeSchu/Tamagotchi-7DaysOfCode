using System.Text.Json.Serialization;

namespace ConsoleApp1.Models;

    public class AbilityContainer
    {
        [JsonPropertyName("ability")]
        public AbilityInfo Ability { get; set; }
    }

    public class AbilityInfo
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
    }

    public class TypeContainer
    {
        [JsonPropertyName("type")]
        public PokemonType Type { get; set; }
    }
    public class PokemonType
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
    }

    public class PokemonApiResponse
    {
        public string Name { get; set; }
        public List<AbilityContainer> Abilities { get; set; }
        public List<TypeContainer> Types { get; set; }
    }

