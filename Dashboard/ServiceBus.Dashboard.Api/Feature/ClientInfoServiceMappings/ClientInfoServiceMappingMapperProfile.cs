using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.ClientInfoServiceMappings.Commands;
using ServiceBus.Dashboard.Feature.ClientInfoServiceMappings.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;


namespace ServiceBus.Dashboard.Feature.ClientInfoServiceMappings
{
    public class ClientInfoServiceMappingMapperProfile : Profile
    {
        public ClientInfoServiceMappingMapperProfile()
        {
            CreateMap<CreateClientInfoServiceMappingCommand, ClientInfoServiceMapping>()
                .ForMember(dest => dest.EsbApiId, opt => opt.MapFrom(src => src.EsbApiId))
                .ForMember(dest => dest.ClientInfoServiceId, opt => opt.MapFrom(src => src.ClientInfoServiceId));


            CreateMap<ClientInfoServiceMappingDTO, ClientInfoServiceMappingApis>()
                .ForMember(dest => dest.EsbApiId, opt => opt.MapFrom(src => src.EsbApiId))
                .ForMember(dest => dest.ClientInfoServiceId, opt => opt.MapFrom(src => src.ClientInfoServiceId))
                .ReverseMap()
                .ForMember(dest => dest.EsbApiId, opt => opt.MapFrom(src => src.EsbApiId))
                .ForMember(dest => dest.ClientInfoServiceId, opt => opt.MapFrom(src => src.ClientInfoServiceId));

            CreateMap<ClientInfoServiceMappingDTO, ClientInfoServiceMapping>()
                .ForMember(dest => dest.EsbApiId, opt => opt.MapFrom(src => src.EsbApiId))
                .ForMember(dest => dest.ClientInfoServiceId, opt => opt.MapFrom(src => src.ClientInfoServiceId))
                .ReverseMap()
                .ForMember(dest => dest.EsbApiId, opt => opt.MapFrom(src => src.EsbApiId))
                .ForMember(dest => dest.ClientInfoServiceId, opt => opt.MapFrom(src => src.ClientInfoServiceId));

            CreateMap<UpdateClientInfoServiceMappingCommand, ClientInfoServiceMapping>()
                .ForMember(dest => dest.EsbApiId, opt => opt.MapFrom(src => src.EsbApiId))
                .ForMember(dest => dest.ClientInfoServiceId, opt => opt.MapFrom(src => src.ClientInfoServiceId));
        }
    }
}