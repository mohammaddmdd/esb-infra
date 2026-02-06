using AutoMapper;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BankVersion.Commands;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BankVersion.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;

namespace ServiceBus.Dashboard.Api.Feature.BankVersions
{
    public class BankVersionMapperProfile : Profile
    {
        public BankVersionMapperProfile()
        {

            CreateMap<BankVersionDTO, BankVersion>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Bank_Name, opt => opt.MapFrom(src => src.Bank_Name))
                .ForMember(dest => dest.Using_Version, opt => opt.MapFrom(src => long.Parse(src.Using_Version)))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.InsertDate, opt => opt.MapFrom(src => src.InsertDate));

            CreateMap<BankVersion, BankVersionDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Bank_Name, opt => opt.MapFrom(src => src.Bank_Name))
                .ForMember(dest => dest.Using_Version, opt => opt.MapFrom(src => src.Using_Version.ToFileVersion()))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.InsertDate, opt => opt.MapFrom(src => src.InsertDate));

            CreateMap<BankVersion, CreateBankVersionCommand>()
                .ForMember(dest => dest.Bank_Name, opt => opt.MapFrom(src => src.Bank_Name)).ReverseMap()
                .ForMember(dest => dest.Using_Version, opt => opt.MapFrom(src => long.Parse(src.Using_Version))).ReverseMap()
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description)).ReverseMap();

            CreateMap<BankVersion, UpdateBankVersionCommand>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id)).ReverseMap()
                .ForMember(dest => dest.Bank_Name, opt => opt.MapFrom(src => src.Bank_Name)).ReverseMap()
                .ForMember(dest => dest.Using_Version, opt => opt.MapFrom(src => src.Using_Version.ToString())).ReverseMap()
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description)).ReverseMap();
        }
    }
}