using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Kafka
{
    public interface IKafkaRequestHandler
    {
        Task<ResponseMessage> ProcessKafkaRequest(ExternalRequestModel sameRequestModel);
    }
}
