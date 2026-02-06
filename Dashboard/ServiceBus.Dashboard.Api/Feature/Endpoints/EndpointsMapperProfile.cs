using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.Dashboard.Api.SharedModel.Feature.EndPoints.Models;
using ServiceBus.Dashboard.Api.SharedModel.Feature.EndPoints.Command;

namespace ServiceBus.Dashboard.Api.Feature.EndPoints
{
    public class EndpointsMapperProfile : Profile
    {
        public EndpointsMapperProfile()
        {
            CreateMap<RequestEndPoint, EndpointDTO>()
                .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.CommunicationType, opt => opt.MapFrom(src => src.CommunicationType))
                .ForMember(dest => dest.IncludeCertificate, opt => opt.MapFrom(src => src.IncludeCertificate))
                .ForMember(dest => dest.CertificatePassword, opt => opt.MapFrom(src => src.CertificatePassword))
                .ForMember(dest => dest.ThumbPrint, opt => opt.MapFrom(src => src.ThumbPrint))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address))
                .ForMember(dest => dest.QueueUsername, opt => opt.MapFrom(src => src.QueueUsername))
                .ForMember(dest => dest.QueuePassword, opt => opt.MapFrom(src => src.QueuePassword));

            CreateMap<CreateEndpointCommand, RequestEndPoint>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.CommunicationType, opt => opt.MapFrom(src => src.CommunicationType))
                .ForMember(dest => dest.IncludeCertificate, opt => opt.MapFrom(src => src.IncludeCertificate))
                .ForMember(dest => dest.ThumbPrint, opt => opt.MapFrom(src => src.ThumbPrint))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address))
                .ForMember(dest => dest.QueueUsername, opt => opt.MapFrom(src => src.QueueUsername))
                .ForMember(dest => dest.QueuePassword, opt => opt.MapFrom(src => src.QueuePassword));
        }

    }
}