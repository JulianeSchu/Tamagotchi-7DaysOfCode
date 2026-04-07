using ConsoleApp1.Models;
using AutoMapper;
using System.Linq;

namespace ConsoleApp1.Mappings;

public class PokemonProfile : Profile
{
    public PokemonProfile()
    {
        CreateMap<PokemonApiResponse, Mascote>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Habilidades, opt => opt.MapFrom(src =>
                src.Abilities.Select(a => a.Ability.Name).ToList()))
            .ForMember(dest => dest.Tipos, opt => opt.MapFrom(src =>
                src.Types.Select(t => t.Type.Name).ToList()));
    }
}
