using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.ClientBusinessRuleAccesses.Commands;
using ServiceBus.Dashboard.Feature.ClientBusinessRuleAccesses.Models;

namespace ServiceBus.Dashboard.Api.Feature.ClientBusinessRuleAccesses
{
    public class ClientBusinessRuleAccessesMapperProfile : Profile
    {
        public ClientBusinessRuleAccessesMapperProfile()
        {

            CreateMap<CreateClientBusinessRuleAccessCommand, ClientBusinessRuleAccess>()
                    .ForMember(dest => dest.ParentId, opt => opt.MapFrom(src => src.ParentId))
                    .ForMember(dest => dest.ChildId, opt => opt.MapFrom(src => src.ChildId))
                    .ForMember(dest => dest.CanCreate, opt => opt.MapFrom(src => src.CanCreate))
                    .ForMember(dest => dest.CanRead, opt => opt.MapFrom(src => src.CanRead))
                    .ForMember(dest => dest.CanUpdate, opt => opt.MapFrom(src => src.CanUpdate))
                    .ForMember(dest => dest.CanUpdateMetaData, opt => opt.MapFrom(src => src.CanUpdateMetaData))
                    .ForMember(dest => dest.CanDelete, opt => opt.MapFrom(src => src.CanDelete));


            CreateMap<ClientBusinessRuleAccessDTO, ClientBusinessRuleAccess>()
                .ForMember(dest => dest.ParentId, opt => opt.MapFrom(src => src.ParentId))
                .ForMember(dest => dest.ChildId, opt => opt.MapFrom(src => src.ChildId))
                .ForMember(dest => dest.CanCreate, opt => opt.MapFrom(src => src.CanCreate))
                .ForMember(dest => dest.CanRead, opt => opt.MapFrom(src => src.CanRead))
                .ForMember(dest => dest.CanUpdate, opt => opt.MapFrom(src => src.CanUpdate))
                .ForMember(dest => dest.CanUpdateMetaData, opt => opt.MapFrom(src => src.CanUpdateMetaData))
                .ForMember(dest => dest.CanDelete, opt => opt.MapFrom(src => src.CanDelete))
                .ReverseMap()
                .ForMember(dest => dest.ParentId, opt => opt.MapFrom(src => src.ParentId))
                .ForMember(dest => dest.ChildId, opt => opt.MapFrom(src => src.ChildId))
                .ForMember(dest => dest.CanCreate, opt => opt.MapFrom(src => src.CanCreate))
                .ForMember(dest => dest.CanRead, opt => opt.MapFrom(src => src.CanRead))
                .ForMember(dest => dest.CanUpdate, opt => opt.MapFrom(src => src.CanUpdate))
                .ForMember(dest => dest.CanUpdateMetaData, opt => opt.MapFrom(src => src.CanUpdateMetaData))
                .ForMember(dest => dest.CanDelete, opt => opt.MapFrom(src => src.CanDelete));


            CreateMap<UpdateClientBusinessRuleAccessCommand, ClientBusinessRuleAccess>()
                .ForMember(dest => dest.CanCreate, opt => opt.MapFrom(src => src.CanCreate))
                .ForMember(dest => dest.CanRead, opt => opt.MapFrom(src => src.CanRead))
                .ForMember(dest => dest.CanUpdate, opt => opt.MapFrom(src => src.CanUpdate))
                .ForMember(dest => dest.CanUpdateMetaData, opt => opt.MapFrom(src => src.CanUpdateMetaData))
                .ForMember(dest => dest.CanDelete, opt => opt.MapFrom(src => src.CanDelete))
                ;

        }
    }
}
