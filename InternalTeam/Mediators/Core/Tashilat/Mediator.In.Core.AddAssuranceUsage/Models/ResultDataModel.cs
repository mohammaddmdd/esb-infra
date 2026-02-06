using Newtonsoft.Json;

namespace Mediator.In.Core.AddAssuranceUsage.Models
{
    public class ResultDataModel
    {
        public string Amount { get; set; }
        public string AssuranceSerial { get; set; }
        public string Operation { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionCode { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Amount = responseModel.Amount,
                AssuranceSerial = responseModel.AssuranceSerial,
                Operation = responseModel.Operation,
                TransactionCode = responseModel.transactionCode == "-1" ? null : responseModel.transactionCode
            };
        }
    }
}
