using System;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Entities;
using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.ResultMessage.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.ResultMessage.Models;

namespace ServiceBus.Dashboard.Api.Feature.ResultMessage
{
    public class ResultMessageMapperProfile: Profile
    {
        public ResultMessageMapperProfile()
        {
            CreateMap<ApiGateway.Core.Business.Entities.ResultMessage, ResultMessageDTO>()
                .ForMember(output => output.RsCode, input => input.MapFrom(src => src.RsCode))
                .ForMember(output => output.FaMessage, input => input.MapFrom(src => src.FaMessage))
                .ForMember(output => output.EnMessage, input => input.MapFrom(src => src.EnMessage))
                .ForMember(output => output.Title, input => input.MapFrom(src => src.Title));

            CreateMap<InsertOrUpdateResultMessageCommand, ResultMessageInsertOrUpdateModel>()
                .ForMember(output => output.RsCode, input => input.MapFrom(src => src.RsCode))
                .ForMember(output => output.FaMessage, input => input.MapFrom(src => src.FaMessage))
                .ForMember(output => output.EnMessage, input => input.MapFrom(src => src.EnMessage))
                .ForMember(output => output.Title, input => input.MapFrom(src => src.Title));

            CreateMap<ResultMessageInsertOrUpdateModel, ApiGateway.Core.Business.Entities.ResultMessage>()
                .ForMember(output => output.RsCode, input => input.MapFrom(src => src.RsCode))
                .ForMember(output => output.FaMessage, input => input.MapFrom(src => src.FaMessage))
                .ForMember(output => output.EnMessage, input => input.MapFrom(src => src.EnMessage))
                .ForMember(output => output.Title, input => input.MapFrom(src => src.Title));
        }
    }
}
