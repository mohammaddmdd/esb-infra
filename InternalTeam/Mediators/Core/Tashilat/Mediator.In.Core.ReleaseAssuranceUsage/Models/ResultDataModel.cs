using Newtonsoft.Json;

namespace Mediator.In.Core.ReleaseAssuranceUsage.Models
{
    public class ResultDataModel
    {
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
                AssuranceSerial = responseModel.AssuranceSerial,
                Operation = responseModel.Operation,
                TransactionCode = responseModel.transactionCode == "-1" ? null : responseModel.transactionCode
            };
        }
    }
}
