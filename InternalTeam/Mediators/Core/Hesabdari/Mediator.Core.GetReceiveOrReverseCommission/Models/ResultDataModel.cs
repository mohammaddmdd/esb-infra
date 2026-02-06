using Newtonsoft.Json;

namespace Mediator.Core.GetReceiveOrReverseCommission.Models
{
    public class ResultDataModel
    {
        public string DocumentNumber { get; set; }
        public string TransactionCode { get; set; }
        public string TransactionId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CommissionAmount { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel, string transactionId)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                DocumentNumber = responseModel.DocumentNumber,
                TransactionCode = responseModel.TransactionCode,
                TransactionId = transactionId,
                CommissionAmount = responseModel.CommissionAmount
            };
        }
    }
}