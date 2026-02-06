using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleEndPoints.Command;

namespace ServiceBus.Dashboard.Api.Feature.ModuleEndPoints
{
    public class ModuleEndpointsMapperProfile: Profile
    {
        public ModuleEndpointsMapperProfile()
        {
            CreateMap<UpdateModuleEndpointCommand, ModuleEndpointUpdateModel>()
                .ForMember(dest => dest.Url, opt => opt.MapFrom(src => src.Url.Trim(' ')))
                .ForMember(dest => dest.SSLPolicy, opt => opt.MapFrom(src => src.SSLPolicy))
                .ForMember(dest => dest.IsCertificateDeleted, opt => opt.MapFrom(src => src.IsCertificateDeleted));
        }

    }
}
