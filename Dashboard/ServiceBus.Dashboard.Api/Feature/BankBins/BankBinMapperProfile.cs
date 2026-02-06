using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BankBins.Commands;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BankBins.Models;

namespace ServiceBus.Dashboard.Api.Feature.BankBins
{
    public class BankBinMapperProfile : Profile
    {
        public BankBinMapperProfile()
        {

            CreateMap<BankBinDTO, BankBin>()
                .ForMember(dest => dest.FaName, opt => opt.MapFrom(src => src.FaName))
                .ReverseMap()
                .ForMember(dest => dest.FaName, opt => opt.MapFrom(src => src.FaName));

            CreateMap<BankBin, BankBinDTO>()
                .ForMember(dest => dest.FaName, opt => opt.MapFrom(src => src.FaName))
                .ReverseMap()
                .ForMember(dest => dest.FaName, opt => opt.MapFrom(src => src.FaName));

            CreateMap<BankBin, CreateBankBinCommand>()
                .ForMember(dest => dest.FaName, opt => opt.MapFrom(src => src.FaName))
                .ReverseMap()
                .ForMember(dest => dest.FaName, opt => opt.MapFrom(src => src.FaName));

            CreateMap<BankBin, UpdateBankBinCommand>()
                .ForMember(dest => dest.FaName, opt => opt.MapFrom(src => src.FaName))
                .ReverseMap()
                .ForMember(dest => dest.FaName, opt => opt.MapFrom(src => src.FaName));
        }
    }
}