using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Mediators.Models;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Mediators.Command;

namespace ServiceBus.Dashboard.Api.Feature.Mediators
{
    public class MediatorsMapperProfile : Profile
    {
        public MediatorsMapperProfile()
        {
            CreateMap<Mediator, MediatorDTO>()
                .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.EndpointAddressId, opt => opt.MapFrom(src => src.RequestEndPoint.Id))
                .ForMember(dest => dest.EndpointAddressName, opt => opt.MapFrom(src => src.RequestEndPoint.Name))
                .ForMember(dest => dest.EndpointAddressPath, opt => opt.MapFrom(src => src.RequestEndPoint.Address))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.NameSpace, opt => opt.MapFrom(src => src.NameSpace))
                .ForMember(dest => dest.Zone, opt => opt.MapFrom(src => src.Zone))
                .ForMember(dest => dest.RequestTimeout, opt => opt.MapFrom(src => src.RequestTimeout))
                .ForMember(dest => dest.SkipProviderErrors, opt => opt.MapFrom(src => src.SkipProviderErrors))
                .ForMember(dest => dest.MediatorType, opt => opt.MapFrom(src => src.MediatorType))
                .ForMember(dest => dest.AttachPath, opt => opt.MapFrom(src => src.AttachPath))
                .ForMember(dest => dest.UsingVersion, opt => opt.MapFrom(src => src.UsingVersion))
                .ForMember(dest => dest.Reversible, opt => opt.MapFrom(src => src.Reversible));


            CreateMap<CreateMediatorCommand, MediatorCreateModel>()
                  .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Guid))
                  .ForMember(dest => dest.AttachPath, opt => opt.MapFrom(src => src.AttachPath))
                .ForMember(dest => dest.EndpointAddressId, opt => opt.MapFrom(src => src.EndpointAddressId))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.Trim(' ')))
                .ForMember(dest => dest.Namespace, opt => opt.MapFrom(src => src.NameSpace.Trim(' ')))
                .ForMember(dest => dest.Zone, opt => opt.MapFrom(src => src.Zone))
                .ForMember(dest => dest.RequestTimeout, opt => opt.MapFrom(src => src.RequestTimeout))
                .ForMember(dest => dest.SkipProviderErrors, opt => opt.MapFrom(src => src.SkipProviderErrors))
                .ForMember(dest => dest.UsingVersion, opt => opt.MapFrom(src => src.UsingVersion))
                .ForMember(dest => dest.Reversible, opt => opt.MapFrom(src => src.Reversible));

            CreateMap<MediatorCreateModel, MediatorDTO>()
                .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Guid))
                .ForMember(dest => dest.EndpointAddressId, opt => opt.MapFrom(src => src.EndpointAddressId))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.NameSpace, opt => opt.MapFrom(src => src.Namespace))
                .ForMember(dest => dest.Zone, opt => opt.MapFrom(src => src.Zone))
                .ForMember(dest => dest.RequestTimeout, opt => opt.MapFrom(src => src.RequestTimeout))
                .ForMember(dest => dest.SkipProviderErrors, opt => opt.MapFrom(src => src.SkipProviderErrors))
                .ForMember(dest => dest.AttachPath, opt => opt.MapFrom(src => src.AttachPath))
                .ForMember(dest => dest.UsingVersion, opt => opt.MapFrom(src => src.UsingVersion))
                .ForMember(dest => dest.Reversible, opt => opt.MapFrom(src => src.Reversible));

            CreateMap<MediatorDTO, Mediator>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Guid))
                .ForPath(dest => dest.RequestEndPoint.Id, opt => opt.MapFrom(src => src.EndpointAddressId))
                .ForPath(dest => dest.RequestEndPoint.Name, opt => opt.MapFrom(src => src.EndpointAddressName))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.NameSpace, opt => opt.MapFrom(src => src.NameSpace))
                .ForMember(dest => dest.Zone, opt => opt.MapFrom(src => src.Zone))
                .ForMember(dest => dest.AttachPath, opt => opt.MapFrom(src => src.AttachPath))
                .ForMember(dest => dest.RequestTimeout, opt => opt.MapFrom(src => src.RequestTimeout))
                .ForMember(dest => dest.SkipProviderErrors, opt => opt.MapFrom(src => src.SkipProviderErrors))
                .ForMember(dest => dest.MediatorType, opt => opt.MapFrom(src => src.MediatorType))
                .ForMember(dest => dest.UsingVersion, opt => opt.MapFrom(src => src.UsingVersion))
                .ForMember(dest => dest.Reversible, opt => opt.MapFrom(src => src.Reversible));

            CreateMap<CreateMediatorCommand, Mediator>()
                .ForPath(dest => dest.Id, opt => opt.MapFrom(src => src.Guid))
                .ForPath(dest => dest.RequestEndPoint.Id, opt => opt.MapFrom(src => src.EndpointAddressId))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.NameSpace, opt => opt.MapFrom(src => src.NameSpace))
                .ForMember(dest => dest.Zone, opt => opt.MapFrom(src => src.Zone))
                .ForMember(dest => dest.RequestTimeout, opt => opt.MapFrom(src => src.RequestTimeout))
                .ForMember(dest => dest.SkipProviderErrors, opt => opt.MapFrom(src => src.SkipProviderErrors))
                .ForMember(dest => dest.MediatorType, opt => opt.MapFrom(src => src.MediatorType))
                .ForMember(dest => dest.AttachPath, opt => opt.MapFrom(src => src.AttachPath))
                .ForMember(dest => dest.UsingVersion, opt => opt.MapFrom(src => src.UsingVersion))
                .ForMember(dest => dest.Reversible, opt => opt.MapFrom(src => src.Reversible));

            CreateMap<MediatorRegex, MediatorRegexDTO>()
                .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.RegexRollId, opt => opt.MapFrom(src => src.RegexRoll.Id))
                .ForMember(dest => dest.LogPort, opt => opt.MapFrom(src => src.LogPort))
                .ForMember(dest => dest.ReplacePattern, opt => opt.MapFrom(src => src.ReplacePattern))
                .ForMember(dest => dest.RegexRollDescription, opt => opt.MapFrom(src => src.RegexRoll.Description))
                .ForMember(dest => dest.RegexRollName, opt => opt.MapFrom(src => src.RegexRoll.Name))
                .ForMember(dest => dest.RegexRollPattern, opt => opt.MapFrom(src => src.RegexRoll.Pattern))
                .ForMember(dest => dest.RegexInput, opt => opt.MapFrom(src => src.RegexInput));

            CreateMap<MediatorRegexDTO, MediatorRegex>()
              .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Guid))
              .ForPath(dest => dest.RegexRoll.Id, opt => opt.MapFrom(src => src.RegexRollId))
              .ForMember(dest => dest.LogPort, opt => opt.MapFrom(src => src.LogPort))
              .ForMember(dest => dest.ReplacePattern, opt => opt.MapFrom(src => src.ReplacePattern))
              .ForPath(dest => dest.RegexRoll.Description, opt => opt.MapFrom(src => src.RegexRollDescription))
              .ForPath(dest => dest.RegexRoll.Name, opt => opt.MapFrom(src => src.RegexRollName))
              .ForPath(dest => dest.RegexRoll.Pattern, opt => opt.MapFrom(src => src.RegexRollPattern))
              .ForMember(dest => dest.RegexInput, opt => opt.MapFrom(src => src.RegexInput));


            CreateMap<MediatorRegex, MediatorRegexUpdateModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.LogPort, opt => opt.MapFrom(src => src.LogPort))
                .ForMember(dest => dest.ReplacePattern, opt => opt.MapFrom(src => src.ReplacePattern))
                .ForMember(dest => dest.RegexInput, opt => opt.MapFrom(src => src.RegexInput));

            CreateMap<MediatorRegexUpdateModel, UpdateMediatorRegexCommand>()
                .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.LogPort, opt => opt.MapFrom(src => src.LogPort))
                .ForMember(dest => dest.ReplacePattern, opt => opt.MapFrom(src => src.ReplacePattern))
                .ForMember(dest => dest.RegexRollId, opt => opt.MapFrom(src => src.RegexRollId))
                .ForMember(dest => dest.RegexInput, opt => opt.MapFrom(src => src.RegexInput));

            CreateMap<UpdateMediatorRegexCommand, MediatorRegexUpdateModel>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Guid))
            .ForMember(dest => dest.LogPort, opt => opt.MapFrom(src => src.LogPort))
            .ForMember(dest => dest.ReplacePattern, opt => opt.MapFrom(src => src.ReplacePattern))
            .ForMember(dest => dest.RegexRollId, opt => opt.MapFrom(src => src.RegexRollId))
            .ForMember(dest => dest.RegexInput, opt => opt.MapFrom(src => src.RegexInput));

            CreateMap<CreateMediatorRegexCommand, MediatorRegexCreateModel>()
                .ForMember(dest => dest.LogPort, opt => opt.MapFrom(src => src.LogPort))
                .ForMember(dest => dest.MediatorId, opt => opt.MapFrom(src => src.MediatorId))
                .ForMember(dest => dest.RegexRollId, opt => opt.MapFrom(src => src.RegexRollId))
                .ForMember(dest => dest.ReplacePattern, opt => opt.MapFrom(src => src.ReplacePattern))
                .ForMember(dest => dest.RegexInput, opt => opt.MapFrom(src => src.RegexInput));

            CreateMap<RegexRoll, RegexRollDTO>()
                .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.Pattern, opt => opt.MapFrom(src => src.Pattern));

        }

    }
}