using AutoMapper;
using Jerion.Order.Application.Responses;
using Jerion.Order.Domain.Entities;

namespace Jerion.Order.Application.Mapper;

public class DomainToResponseMapper : Profile
{
    public DomainToResponseMapper()
    {
        CreateMap<Cidade, CidadeResponse>(MemberList.Destination)
            .ForMember(dest => dest.Regiao, opt => opt.MapFrom(source => source.Estado.Regiao.Nome))
            .ForMember(dest => dest.Estado, opt => opt.MapFrom(source => source.Estado.Nome))
            .ForMember(dest => dest.Uf, opt => opt.MapFrom(source => source.Estado.UF));

        CreateMap<Uf, UfResponse>(MemberList.Destination)
            .ForMember(dest => dest.Regiao, opt => opt.MapFrom(source => source.Regiao.Nome));

        CreateMap<Regiao, RegiaoResponse>(MemberList.Destination);
    }
}