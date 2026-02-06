using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.DashboardModels.ModuleApiPostmanModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Postman.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Postman.Models;
using System.Linq;

namespace ServiceBus.Dashboard.Api.Feature.Postman
{
    public class ModuleApiPostmanMapperProfile : Profile
    {
        public ModuleApiPostmanMapperProfile()
        {
            CreateMap<ModuleApiPostman, ModuleApiPostmanDTO>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
            .ForMember(dest => dest.ModuleId, opt => opt.MapFrom(src => src.ModuleId))
            .ForMember(dest => dest.ModuleApiId, opt => opt.MapFrom(src => src.ModuleApiId));

            CreateMap<ModuleApiPostmanCreateModel, ModuleApiPostmanModel>()
           .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
           .ForMember(dest => dest.ModuleId, opt => opt.MapFrom(src => src.ModuleId))
           .ForMember(dest => dest.ModuleApiId, opt => opt.MapFrom(src => src.ModuleApiId))
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items));

            CreateMap<UpdateModuleApiPostmanCommand, ModuleApiPostmanModel>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
            .ForMember(dest => dest.ModuleId, opt => opt.MapFrom(src => src.ModuleId))
            .ForMember(dest => dest.ModuleApiId, opt => opt.MapFrom(src => src.ModuleApiId))
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items));

            CreateMap<ModuleApiPostmanItem, ModuleApiPostmanItemDTO>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
            .ForMember(dest => dest.AcceptVersion, opt => opt.MapFrom(src => src.AcceptVersion))
            .ForMember(dest => dest.ItemBody, opt => opt.MapFrom(src => src.ItemBody))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.ModuleApiPostmanId, opt => opt.MapFrom(src => src.ModuleApiPostmanId));

            CreateMap<CreateModuleApiPostmanItemCommand, ModuleApiPostmanItemModel>()
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
            .ForMember(dest => dest.AcceptVersion, opt => opt.MapFrom(src => src.AcceptVersion))
            .ForMember(dest => dest.ItemBody, opt => opt.MapFrom(src => src.ItemBody))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.ModuleApiPostmanId, opt => opt.MapFrom(src => src.ModuleApiPostmanId));

            CreateMap<UpdateModuleApiPostmanItemCommand, ModuleApiPostmanItemModel>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
            .ForMember(dest => dest.AcceptVersion, opt => opt.MapFrom(src => src.AcceptVersion))
            .ForMember(dest => dest.ItemBody, opt => opt.MapFrom(src => src.ItemBody))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.ModuleApiPostmanId, opt => opt.MapFrom(src => src.ModuleApiPostmanId));

            //CreateMap<CreateModuleApiPostmanCommand, ModuleApiPostmanCreateModel>()
            //.ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
            //.ForMember(dest => dest.ModuleId, opt => opt.MapFrom(src => src.ModuleId))
            //.ForMember(dest => dest.ModuleApiId, opt => opt.MapFrom(src => src.ModuleApiId))
            //.ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items));

            //CreateMap<UpdateModuleApiPostmanCommand, ModuleApiPostmanCreateModel>()
            //.ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            //.ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
            //.ForMember(dest => dest.ModuleId, opt => opt.MapFrom(src => src.ModuleId))
            //.ForMember(dest => dest.ModuleApiId, opt => opt.MapFrom(src => src.ModuleApiId))
            //.ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items));

            CreateMap<CreateModuleApiPostmanCommand, ModuleApiPostmanCreateModel>()
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
            .ForMember(dest => dest.ModuleId, opt => opt.MapFrom(src => src.ModuleId))
            .ForMember(dest => dest.ModuleApiId, opt => opt.MapFrom(src => src.ModuleApiId))
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items));

            CreateMap<CreateModuleApiPostmanItemCommand, ModuleApiPostmanItemCreateModel>()
            .ForMember(dest => dest.ModuleApiPostmanId, opt => opt.MapFrom(src => src.ModuleApiPostmanId))
            .ForMember(dest => dest.ItemBody, opt => opt.MapFrom(src => src.ItemBody))
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
            .ForMember(dest => dest.AcceptVersion, opt => opt.MapFrom(src => src.AcceptVersion))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description));

            CreateMap<UpdateModuleApiPostmanItemCommand, ModuleApiPostmanItemUpdateModel>()
            .ForMember(dest => dest.ModuleApiPostmanId, opt => opt.MapFrom(src => src.ModuleApiPostmanId))
            .ForMember(dest => dest.ItemBody, opt => opt.MapFrom(src => src.ItemBody))
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
            .ForMember(dest => dest.AcceptVersion, opt => opt.MapFrom(src => src.AcceptVersion))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description));


            CreateMap<ModuleApiPostmanItemUpdateModel, UpdateModuleApiPostmanItemCommand>()
            .ForMember(dest => dest.ModuleApiPostmanId, opt => opt.MapFrom(src => src.ModuleApiPostmanId))
            .ForMember(dest => dest.ItemBody, opt => opt.MapFrom(src => src.ItemBody))
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
            .ForMember(dest => dest.AcceptVersion, opt => opt.MapFrom(src => src.AcceptVersion))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description));
        }
    }
}
