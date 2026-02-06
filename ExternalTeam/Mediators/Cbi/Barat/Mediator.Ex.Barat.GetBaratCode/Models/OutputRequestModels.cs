using Mediator.Ex.Barat.GetBaratCode.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Barat.GetBaratCode.Models
{
    public class OutputRequest
    {
        [JsonProperty("senderBranchSwiftCode")]
        public string SenderBranchSwiftCode { get; set; }

        [JsonProperty("callReferenceId")]
        public string CallReferenceId { get; set; }

        [JsonProperty("amount")]
        public long Amount { get; set; }

        [JsonProperty("baratDueDate")]
        public string BaratDueDate { get; set; }

        [JsonProperty("issuer")]
        public IssuerOutput Issuer { get; set; }

        [JsonProperty("beneficiary")]
        public BeneficiaryOutput Beneficiary { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                 Amount = inputRequest.Amount,
                 BaratDueDate = inputRequest.BaratDueDate,
                 CallReferenceId = inputRequest.CallReferenceId,
                 Issuer = IssuerOutput.Create(inputRequest.Issuer),
                 SenderBranchSwiftCode = inputRequest.SenderBranchSwiftCode,
                 Beneficiary = BeneficiaryOutput.Create(inputRequest.Beneficiary),
            };
        }
    }
}
