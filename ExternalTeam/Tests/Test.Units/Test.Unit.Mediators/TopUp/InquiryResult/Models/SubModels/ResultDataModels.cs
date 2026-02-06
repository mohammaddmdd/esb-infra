using Newtonsoft.Json;

namespace Test.Unit.Mediators.TopUp.InquiryResult.Models.SubModels
{
    public class ResultDataTest
    {
        public int? Company { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EbtekarDataTest Ebtekar { get; set; }

        internal static ResultDataTest Create(InputRequestTest inputRequest, QueueResultDataTest data)
        {
            if (inputRequest == null || data == null) return null;
            return new ResultDataTest
            {
                Company = inputRequest.Company,
                Ebtekar = EbtekarDataTest.Create(data)
            };
        }
    }
    public class QueueResultDataTest
    {
        public string TransactionID { get; set; }
    }
}
