
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;

namespace Mediator.Ex.Pod.SmsService.Models.SubModels
{
    public class ContentOutputRequest
    {
        [JsonProperty("content")]
        public string Content { get; set; }

        [JsonProperty("mobileNumbers")]
        public List<string> MobileNumbers { get; set; }

        [JsonProperty("ssoIds")]
        public List<long> SsoIds { get; set; }

        [JsonProperty("userIds")]
        public List<long> UserIds { get; set; }

        [JsonProperty("receiverType")]
        public string ReceiverType { get; set; }

        [JsonProperty("linkId")]
        public string LinkId { get; set; }
       

        internal static ContentOutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new ContentOutputRequest
            {
                Content = inputRequest.MessageBody,
               // LinkId = inputRequest.LinkId,
                MobileNumbers = inputRequest.MobileNumbers,
                ReceiverType = "MOBILE",
               // SsoIds = inputRequest.SsoIds,
                //UserIds = inputRequest.UserIds
            };
        }
    }
}
