using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Feature.Banks.Models;


namespace ServiceBus.Dashboard.Feature.Banks
{
    public class BanksMapperProfile : Profile
    {
        public BanksMapperProfile()
        {

            CreateMap<BankDTO, Bank>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ReverseMap()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name));
        }
    }
}