using Newtonsoft.Json;

namespace Mediator.Ex.Barat.CancelCode.Models
{
    public class OutputRequest
    {
        [JsonProperty("senderBranchSwiftCode")]
        public string SenderBranchSwiftCode { get; set; }

        [JsonProperty("callReferenceId")]
        public string CallReferenceId { get; set; }

        [JsonProperty("baratCode")]
        public string BaratCode { get; set; }

        [JsonProperty("issuerNationalIdNumber")]
        public string IssuerNationalIdNumber { get; set; }

        [JsonProperty("issuerCustomerType")]
        public string IssuerCustomerType { get; set; }

        public static OutputRequest Create(InputRequest input)
        {
            if (input is null) 
                return null;
            return new OutputRequest
            {
                BaratCode = input.BaratCode,
                CallReferenceId = input.CallReferenceId,
                IssuerCustomerType = input.IssuerCustomerType,
                SenderBranchSwiftCode = input.SenderBranchSwiftCode,
                IssuerNationalIdNumber = input.IssuerNationalIdNumber,
            };
        }
    }
}
