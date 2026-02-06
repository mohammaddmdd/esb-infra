using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Simata.EndorsementRequest.Models
{
    public class OutputRequestTest
    {
        [JsonProperty("issuerNN")]
        public string IssuerNN { get; set; }
        [JsonProperty("issuerSanaCode")]
        public string IssuerSanaCode { get; set; }
        [JsonProperty("issuerCellphone")]
        public long IssuerCellphone { get; set; }
        [JsonProperty("issuerAccountNumber")]
        public string IssuerAccountNumber { get; set; }
        [JsonProperty("issuerAddress")]
        public string IssuerAddress { get; set; }
        [JsonProperty("recipientType")]
        public string RecipientType { get; set; }
        [JsonProperty("recipientNN")]
        public string RecipientNN { get; set; }
        [JsonProperty("recipientSanaCode")]
        public string RecipientSanaCode { get; set; }
        [JsonProperty("recipientCellphone")]
        public long RecipientCellphone { get; set; }
        [JsonProperty("recipientFullName")]
        public string RecipientFullName { get; set; }
        [JsonProperty("recipientAddress")]
        public string RecipientAddress { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        public static OutputRequestTest Create(InputRequestTest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequestTest()
            {
                IssuerNN = inputRequest.IssuerNN,
                IssuerSanaCode = inputRequest.IssuerSanaCode,
                IssuerCellphone = inputRequest.IssuerCellphone,
                IssuerAccountNumber = inputRequest.IssuerAccountNumber,
                IssuerAddress = inputRequest.IssuerAddress,
                RecipientType = inputRequest.RecipientType,
                RecipientNN = inputRequest.RecipientNN,
                RecipientSanaCode = inputRequest.RecipientSanaCode,
                RecipientCellphone = inputRequest.RecipientCellphone,
                RecipientFullName = inputRequest.RecipientFullName,
                RecipientAddress = inputRequest.RecipientAddress,
                Description = inputRequest.Description,
                PromissoryId = inputRequest.PromissoryId,
            };
        }
    }
}
