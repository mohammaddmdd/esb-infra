using Mediator.In.ModernBanking.GetCardDepositBookRecords.Helpers;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.GetCardDepositBookRecords.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> GenerateQueryStringRequest(InputRequest inputRequest, IDispatcherMessage dispatcherMessage)
        {
            var requestDictionary = new Dictionary<string, string>();
            AddRequestDictionery(inputRequest, dispatcherMessage, ref requestDictionary);
            requestDictionary.Add("subsystem", inputRequest.SubSystem.ToString());

            return requestDictionary;
        }

        public static void AddRequestDictionery(InputRequest inputRequest, IDispatcherMessage dispatcherMessage, ref Dictionary<string, string> requestDictionery)
        {
            requestDictionery = new Dictionary<string, string>();

            if (!String.IsNullOrEmpty(inputRequest.Type))
                requestDictionery.Add("type", inputRequest.Type);

            if (inputRequest.IsSource.HasValue)
                requestDictionery.Add("isSource", inputRequest.IsSource.ToString().ToLower());

            if (!string.IsNullOrEmpty(inputRequest.RequestId))
                dispatcherMessage.RequestHeaders["RequestId"] = new[] { inputRequest.RequestId };

        }

    }
}
