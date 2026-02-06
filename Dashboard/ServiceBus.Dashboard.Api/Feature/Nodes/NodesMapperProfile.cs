using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.AMQueues.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.AMQueues.Models;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Nodes.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Nodes.Models;

namespace ServiceBus.Dashboard.Api.Feature.Nodes
{
    public class NodesMapperProfile : Profile
    {
        public NodesMapperProfile()
        {

            CreateMap<Node, NodeDTO>()
                    .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                    .ForMember(dest => dest.Ip, opt => opt.MapFrom(src => src.Ip))
                    .ForMember(dest => dest.MachineName, opt => opt.MapFrom(src => src.MachineName));


            CreateMap<CreateNodeCommand, Node>()
                    .ForMember(dest => dest.Ip, opt => opt.MapFrom(src => src.Ip))
                    .ForMember(dest => dest.MachineName, opt => opt.MapFrom(src => src.MachineName));

        }

    }
}