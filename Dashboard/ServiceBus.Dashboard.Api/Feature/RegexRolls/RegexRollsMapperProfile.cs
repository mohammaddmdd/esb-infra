using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.Dashboard.Api.SharedModel.Feature.RegexRolls.Models;
using ServiceBus.Dashboard.Api.SharedModel.Feature.RegexRolls.Command;

namespace ServiceBus.Dashboard.Api.Feature.RegexRolls
{
    public class RegexRollsMapperProfile : Profile
    {
        public RegexRollsMapperProfile()
        {
            CreateMap<RegexRoll, RegexRollDTO>()
                .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Pattern, opt => opt.MapFrom(src => src.Pattern))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description));

            CreateMap<CreateRegexRollCommand, RegexRoll>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Pattern, opt => opt.MapFrom(src => src.Pattern))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description));

        }

    }
}