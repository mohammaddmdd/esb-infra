using Apache.NMS;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Cms.GetOrganizations.Models
{
    public class OutputRequestModel
    {
        [JsonProperty("organizationName", NullValueHandling = NullValueHandling.Ignore)]
        public string OrganizationName { get; set; }
        [JsonProperty("customerNumber", NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerNumber { get; set; }
        [JsonProperty("organizationCode", NullValueHandling = NullValueHandling.Ignore)]
        public int? OrganizationCode { get; set; }
        [JsonProperty("firstResult")]
        public int FirstResult { get; set; }
        [JsonProperty("maxResult")]
        public int MaxResult { get; set; }
        public static OutputRequestModel CreateRequestModelContent(InputRequestModel inputRequest)
        {

            return new OutputRequestModel
            {
                FirstResult = inputRequest.FirstResult,
                MaxResult = inputRequest.MaxResult,
                OrganizationName = string.IsNullOrEmpty(inputRequest.OrganizationName) ? null : inputRequest.OrganizationName,
                CustomerNumber = string.IsNullOrEmpty(inputRequest.CustomerNumber) ? null : inputRequest.CustomerNumber,
                OrganizationCode = inputRequest.OrganizationCode == null || !inputRequest.OrganizationCode.HasValue ? null : inputRequest.OrganizationCode,
            };
        }
        public static ExternalQueueRequestModel CreateRequestModelForQueue(DispatcherMessage dispatcherMessage, OutputRequestModel content)
        {
            return ExternalQueueRequestModel.Create(
                requestId: dispatcherMessage.RequestId,
                connectionName: dispatcherMessage.ApiOptions["ESB-CMS-QueueConnectionName"],
                connectionUriString: dispatcherMessage.GetEndPoint(),
                content: content.ToSafeJson(),
                writeQueue: "organizationIn",
                readQueue: "organizationOut",
                isAsync: false,
                requestTimeout: dispatcherMessage.GetRequestTimeout(),
                consumerListenerIsActive: true,
                readWriteMode: QueueRequestReadWrite.TextMessage,
                acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                username: dispatcherMessage.ApiOptions["ESB-CMS-QueueUsername"],
                password: dispatcherMessage.ApiOptions["ESB-CMS-QueuePassword"],
                extraData: null,
                priority: MsgPriority.VeryHigh,
                sendNmsReplyTo: false);
        }
    }
}
