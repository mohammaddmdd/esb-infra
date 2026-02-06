using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.ClientInfoAccesses.Commands;
using ServiceBus.Dashboard.Api.SharedModel.Feature.ClientInfoServiceMappings.Commands;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Scopes.Commands;
using ServiceBus.Dashboard.Feature.ClientInfoAccesses.Models;
using ServiceBus.Dashboard.Feature.ClientInfoServiceMappings.Models;
using ServiceBus.Dashboard.Feature.Scopes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;


namespace ServiceBus.Dashboard.Feature.Scopes
{
    public class ScopeMapperProfile : Profile
    {
        public ScopeMapperProfile()
        {
            CreateMap<CreateScopeCommand, Scope>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.Trim(' ')))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                ;

            CreateMap<CreateScopeModuleApiCommand, ScopeModuleApi>()
                .ForMember(dest => dest.ScopeId, opt => opt.MapFrom(src => src.ScopeId))
                .ForMember(dest => dest.ModuleApiId, opt => opt.MapFrom(src => src.ModuleApiId))
                ;


            CreateMap<ScopeDTO, Scope>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ReverseMap()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description));

            CreateMap<ScopeModuleApiDTO, ScopeModuleApi>()
                .ForMember(dest => dest.ScopeId, opt => opt.MapFrom(src => src.ScopeId))
                .ForMember(dest => dest.ModuleApiId, opt => opt.MapFrom(src => src.ModuleApiId))
                .ForPath(dest => dest.Scope.Name, opt => opt.MapFrom(src => src.ScopeName))
                .ForPath(dest => dest.ModuleApi.ApiName, opt => opt.MapFrom(src => src.ApiName))
                .ForPath(dest => dest.ModuleApi.OperationId, opt => opt.MapFrom(src => src.OperationId))
                .ForPath(dest => dest.ModuleApi.Module.Name, opt => opt.MapFrom(src => src.ModuleName))
                .ReverseMap()
                .ForMember(dest => dest.ScopeId, opt => opt.MapFrom(src => src.ScopeId))
                .ForMember(dest => dest.ModuleApiId, opt => opt.MapFrom(src => src.ModuleApiId))
                .ForPath(dest => dest.ScopeName, opt => opt.MapFrom(src => src.Scope.Name))
                .ForPath(dest => dest.ApiName, opt => opt.MapFrom(src => src.ModuleApi.ApiName))
                .ForPath(dest => dest.OperationId, opt => opt.MapFrom(src => src.ModuleApi.OperationId))
                .ForPath(dest => dest.ModuleName, opt => opt.MapFrom(src => src.ModuleApi.Module.Name));



            CreateMap<UpdateScopeCommand, Scope>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                ;

        }
    }
}