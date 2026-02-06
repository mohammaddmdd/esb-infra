using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Test.Unit.Mediators.ModernBanking.GetCardDepositBookRecords.Models
{
    public class OutputRequestTerstModel
    {
        public static Dictionary<string, string> GenerateQueryStringRequest(InputRequestTestModel inputRequest, IDispatcherMessage dispatcherMessage)
        {
            var requestDictionary = new Dictionary<string, string>();
            AddRequestDictionery(inputRequest, dispatcherMessage, out requestDictionary);
            requestDictionary.Add("subsystem", inputRequest.SubSystem.ToString());

            return requestDictionary;
        }

        public static void AddRequestDictionery(InputRequestTestModel inputRequest, IDispatcherMessage dispatcherMessage, out Dictionary<string, string> requestDictionery)
        {
            requestDictionery = new Dictionary<string, string>();

            if (!string.IsNullOrEmpty(inputRequest.Type))
                requestDictionery.Add("type", inputRequest.Type);

            if (inputRequest.IsSource.HasValue)
                requestDictionery.Add("IsSource", inputRequest.IsSource.ToString());

            if (!string.IsNullOrEmpty(inputRequest.RequestId))
                dispatcherMessage.RequestHeaders["RequestId"] = new[] { inputRequest.RequestId };

        }

        public static void ValidateToken(IDispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("AccessToken"))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "AccessToken", ParamPath = "Header" } });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { dispatcherMessage.RequestHeaders["AccessToken"].GetValue(0).ToString() };
        }
    }
}