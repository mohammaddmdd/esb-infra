using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.ClientInfoAccesses.Commands;
using ServiceBus.Dashboard.Api.SharedModel.Feature.ClientInfoServiceMappings.Commands;
using ServiceBus.Dashboard.Feature.ClientInfoAccesses.Models;
using ServiceBus.Dashboard.Feature.ClientInfoServiceMappings.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;


namespace ServiceBus.Dashboard.Feature.ClientInfoAccesses
{
    public class ClientInfoAccessMapperProfile : Profile
    {
        public ClientInfoAccessMapperProfile()
        {
            CreateMap<CreateClientInfoAccessCommand, ClientInfoAccess>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.Ip, opt => opt.MapFrom(src => src.Ip))
                .ForMember(dest => dest.GateType, opt => opt.MapFrom(src => src.GateType))
                .ForMember(dest => dest.Access, opt => opt.MapFrom(src => new string('0', 4000)))
                ;


            CreateMap<ClientInfoAccessDTO, ClientInfoAccess>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.Ip, opt => opt.MapFrom(src => src.Ip))
                .ForMember(dest => dest.GateType, opt => opt.MapFrom(src => src.GateType))
                .ForMember(dest => dest.Access, opt => opt.MapFrom(src => src.Access))
                .ReverseMap()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.Ip, opt => opt.MapFrom(src => src.Ip))
                .ForMember(dest => dest.GateType, opt => opt.MapFrom(src => src.GateType))
                .ForMember(dest => dest.Access, opt => opt.MapFrom(src => src.Access));


            CreateMap<UpdateClientInfoAccessCommand, ClientInfoAccess>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.Ip, opt => opt.MapFrom(src => src.Ip))
                .ForMember(dest => dest.GateType, opt => opt.MapFrom(src => src.GateType))
                .ForMember(dest => dest.Access, opt => opt.MapFrom(src => src.Access));

            CreateMap<UpdateClientInfoAccessV2Command, ClientInfoAccess>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.Ip, opt => opt.MapFrom(src => src.Ip))
                .ForMember(dest => dest.GateType, opt => opt.MapFrom(src => src.GateType))
                .ForMember(dest => dest.Access, opt => opt.MapFrom(src => src.Access));

        }
    }
}