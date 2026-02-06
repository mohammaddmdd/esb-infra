using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.MsgMapping.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.MsgMapping.Models;

namespace ServiceBus.Dashboard.Api.Feature.MsgMapping
{
    public class MsgMappingMapperProfile : Profile
    {
        public MsgMappingMapperProfile()
        {
            CreateMap<ThirdPartyMsgMapping, MsgMappingDtO>()
                .ForMember(output => output.SourceName, input => input.MapFrom(src => src.SourceName))
                .ForMember(output => output.SourceRsCode, input => input.MapFrom(src => src.SourceRsCode))
                .ForPath(output => output.IPGRsCode, input => input.MapFrom(src => src.ResultMessage.RsCode))
                .ForPath(output => output.FaMessage, input => input.MapFrom(src => src.ResultMessage.FaMessage))
                .ForPath(output => output.EnMessage, input => input.MapFrom(src => src.ResultMessage.EnMessage))
                .ForPath(output => output.Title, input => input.MapFrom(src => src.ResultMessage.Title));

            CreateMap<MsgMappingCommand, MsgMappingBaseModel>()
                .ForMember(output => output.SourceName, input => input.MapFrom(src => src.SourceName))
                .ForMember(output => output.SourceRsCode, input => input.MapFrom(src => src.SourceRsCode))
                .ForMember(output => output.RsCode, input => input.MapFrom(src => src.IPGRsCode));
        }
    }
}
