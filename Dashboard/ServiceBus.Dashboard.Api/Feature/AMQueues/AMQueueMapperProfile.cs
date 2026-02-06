using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.AMQueues.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.AMQueues.Models;

namespace ServiceBus.Dashboard.Api.Feature.AMQueues
{
    public class AMQueuesMapperProfile : Profile
    {
        public AMQueuesMapperProfile()
        {

            CreateMap<AMQueue, AMQueueDTO>()
                    .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id))
                    .ForMember(dest => dest.InBondQueueName, opt => opt.MapFrom(src => src.InBondQueueName))
                    .ForMember(dest => dest.OutBondQueueName, opt => opt.MapFrom(src => src.OutBondQueueName))
                    .ForMember(dest => dest.CorrellationName, opt => opt.MapFrom(src => src.CorrellationName))
                    .ForMember(dest => dest.InEndPointAddress, opt => opt.MapFrom(src => src.InEndPointAddress))
                    .ForMember(dest => dest.OutEndPointAddress, opt => opt.MapFrom(src => src.OutEndPointAddress))
                    .ForMember(dest => dest.ConcurrentConsumerCount, opt => opt.MapFrom(src => src.ConcurrentConsumerCount))
                    .ForMember(dest => dest.Enabled, opt => opt.MapFrom(src => src.Enabled))
                    .ForMember(dest => dest.InUserName, opt => opt.MapFrom(src => src.InUserName))
                    .ForMember(dest => dest.InPassword, opt => opt.MapFrom(src => src.InPassword))
                    .ForMember(dest => dest.OutUserName, opt => opt.MapFrom(src => src.OutUserName))
                    .ForMember(dest => dest.OutPassword, opt => opt.MapFrom(src => src.OutPassword))
                    .ForMember(dest => dest.AcknowledgementMode, opt => opt.MapFrom(src => src.AcknowledgementMode))
                    .ForMember(dest => dest.AcknowledgementStrategy, opt => opt.MapFrom(src => src.AcknowledgementStrategy))
                    .ForMember(dest => dest.MaxIncomingRequestCheckingInterval, opt => opt.MapFrom(src => src.MaxIncomingRequestCheckingInterval))
                    .ForMember(dest => dest.MaxIncomingRequestCount, opt => opt.MapFrom(src => src.MaxIncomingRequestCount))
                    .ForMember(dest => dest.MsgDeliveryMode, opt => opt.MapFrom(src => src.MsgDeliveryMode))
                    .ForMember(dest => dest.IsBatch, opt => opt.MapFrom(src => src.IsBatch))
                    .ForMember(dest => dest.MaxCount, opt => opt.MapFrom(src => src.MaxCount))
                    .ForMember(dest => dest.MaxTime, opt => opt.MapFrom(src => src.MaxTime))
                    .ForMember(dest => dest.EnableDlqConsumer, opt => opt.MapFrom(src => src.EnableDlqConsumer))
                    .ForMember(dest => dest.EnableCheckingDuplicateMsg, opt => opt.MapFrom(src => src.EnableCheckingDuplicateMsg))
                    .ForMember(dest => dest.DuplicateMsgCheckingInterval, opt => opt.MapFrom(src => src.DuplicateMsgCheckingInterval))
                    .ForMember(dest => dest.ExecutorZone, opt => opt.MapFrom(src => src.ExecutorZone));


            CreateMap<CreateAMQueueCommand, AMQueue>()
                    .ForMember(dest => dest.InBondQueueName, opt => opt.MapFrom(src => src.InBondQueueName.Trim(' ')))
                    .ForMember(dest => dest.OutBondQueueName, opt => opt.MapFrom(src => src.OutBondQueueName.Trim(' ')))
                    .ForMember(dest => dest.CorrellationName, opt => opt.MapFrom(src => src.CorrellationName.Trim(' ')))
                    .ForMember(dest => dest.InEndPointAddress, opt => opt.MapFrom(src => src.InEndPointAddress.Trim(' ')))
                    .ForMember(dest => dest.OutEndPointAddress, opt => opt.MapFrom(src => src.OutEndPointAddress.Trim(' ')))
                    .ForMember(dest => dest.ConcurrentConsumerCount, opt => opt.MapFrom(src => src.ConcurrentConsumerCount))
                    .ForMember(dest => dest.Enabled, opt => opt.MapFrom(src => src.Enabled))
                    .ForMember(dest => dest.InUserName, opt => opt.MapFrom(src => src.InUserName.Trim(' ')))
                    .ForMember(dest => dest.InPassword, opt => opt.MapFrom(src => src.InPassword))
                    .ForMember(dest => dest.ExecutorZone, opt => opt.MapFrom(src => src.ExecutorZone))
                    .ForMember(dest => dest.OutUserName, opt => opt.MapFrom(src => src.OutUserName.Trim(' ')))
                    .ForMember(dest => dest.OutPassword, opt => opt.MapFrom(src => src.OutPassword))
                    .ForMember(dest => dest.AcknowledgementMode, opt => opt.MapFrom(src => src.AcknowledgementMode))
                    .ForMember(dest => dest.AcknowledgementStrategy, opt => opt.MapFrom(src => src.AcknowledgementStrategy))
                    .ForMember(dest => dest.MaxIncomingRequestCheckingInterval, opt => opt.MapFrom(src => src.MaxIncomingRequestCheckingInterval))
                    .ForMember(dest => dest.MaxIncomingRequestCount, opt => opt.MapFrom(src => src.MaxIncomingRequestCount))
                    .ForMember(dest => dest.MsgDeliveryMode, opt => opt.MapFrom(src => src.MsgDeliveryMode))
                    .ForMember(dest => dest.IsBatch, opt => opt.MapFrom(src => src.IsBatch))
                    .ForMember(dest => dest.MaxCount, opt => opt.MapFrom(src => src.MaxCount))
                    .ForMember(dest => dest.MaxTime, opt => opt.MapFrom(src => src.MaxTime))
                    .ForMember(dest => dest.EnableDlqConsumer, opt => opt.MapFrom(src => src.EnableDlqConsumer))
                    .ForMember(dest => dest.EnableCheckingDuplicateMsg, opt => opt.MapFrom(src => src.EnableCheckingDuplicateMsg))
                    .ForMember(dest => dest.DuplicateMsgCheckingInterval, opt => opt.MapFrom(src => src.DuplicateMsgCheckingInterval));

        }

    }
}