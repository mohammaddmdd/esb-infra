using Newtonsoft.Json;

namespace Mediator.Dgt.Cms.CreditCard.ChangeCreditLimit.Models
{
    internal class OutputRequest
    {
        [JsonProperty("fileNumber")]
        public string FileNumber { get; set; }

        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("newCreditLimit")]
        public double NewCreditLimit { get; set; }

        [JsonProperty("changeCreditLimitType")]
        public int ChangeCreditLimitType { get; set; }

        [JsonProperty("feePayType")]
        public int FeePayType { get; set; }

        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                FileNumber = inputRequest.FileNumber,
                BranchCode = inputRequest.BranchCode,
                NewCreditLimit = inputRequest.NewCreditLimit,
                ChangeCreditLimitType = inputRequest.ChangeCreditLimitType,
                FeePayType = inputRequest.FeePayType,
                TransactionId = inputRequest.TransactionId
            };
        }
    }
}
