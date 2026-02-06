using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.ShowDepositSignature.Models.Requests
{
    public class OutputRequestModel
    {
        [JsonProperty("depositOrIban")]
        public string DepositOrIban { get; set; }

        [JsonProperty("amount")]
        public long Amount { get; set; }

        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("identifier")]
        public string Identifier { get; set; }

        public static byte[] Create(InputRequestModel inputRequestModel)
        {
            var outputRequestModel = new List<OutputRequestModel>();

            inputRequestModel.DepositOrIbanRequestList.ForEach(item =>
            {
                outputRequestModel.Add(new OutputRequestModel
                {
                    DepositOrIban = item.DepositOrIban,
                    Amount = item.Amount.ToSafeLong(),
                    Date = item.Date,
                    Identifier = item.Identifier
                });
            });

            return outputRequestModel.ToSafeJson().ConvertToBytes();
        }
    }
}
