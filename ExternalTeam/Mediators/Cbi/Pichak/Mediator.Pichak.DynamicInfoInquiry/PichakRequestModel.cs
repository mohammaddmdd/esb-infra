using Newtonsoft.Json;


namespace Mediator.Pichak.DynamicInfoInquiry
{
    public class PichakRequestModel
    {
        [JsonProperty("sayadId")]
        public string SayadId { get; set; }

        [JsonProperty("amount")]
        public long Amount { get; set; }

        [JsonProperty("dueDate")]
        public string DueDate { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        internal static PichakRequestModel Set(RequestModel requestModel)
        {
            if (requestModel == null)
                return null;

            return new PichakRequestModel()
            {
                SayadId = requestModel.SayadId,
                Amount = requestModel.Amount,
                DueDate = requestModel.DueDate,
                IdCode = requestModel.IdCode,
                IdType = requestModel.IdType
            };
        }
    }
}
