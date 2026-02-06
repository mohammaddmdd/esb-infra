using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Samsonite.SearchCustomer.Models
{
    public class OutputRequestModel
    {
        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("customerNumber")]
        public string CustomerNumber { get; set; }

        [JsonProperty("customerType")]
        public string CustomerType { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        internal static void CreateRequestModel(DispatcherMessage dispatcherMessage, InputRequestModel request)
        {
            dispatcherMessage.SecondaryBodyBytes = new OutputRequestModel()
            {
                //NationalCode = request.NationalCode,
                CustomerNumber = request.CustomerNumber,
                CustomerType = request.CustomerType,
                Type = "customer-info",
            }.ToJson().ConvertToBytes();
        }
    }
}
