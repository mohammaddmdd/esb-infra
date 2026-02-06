using Newtonsoft.Json;

namespace Test.Unit.Mediators.TopUp.Confirmation.Models.SubModels
{
    public class EbtekarResultDataTest
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EbtekarResultDataTestModel Ebtekar { get; set; }

        public static EbtekarResultDataTest Create(ResponseTest response)
        {
            if (response == null) return null;

            return new EbtekarResultDataTest
            {
                Ebtekar = EbtekarResultDataTestModel.Set(response)
            };
        }
    }

    public class EbtekarResultDataTestModel
    {
        public string TransactionID { get; set; }
        public string OrigResponseMessage { get; set; }
        public string CommandStatus { get; set; }
        public string SaleID { get; set; }

        internal static EbtekarResultDataTestModel Set(ResponseTest response)
        {
            if (response is null || response.ResultData is null) return null;

            return new EbtekarResultDataTestModel
            {
                TransactionID = response.ResultData.TransactionID,
                OrigResponseMessage = response.ResultData.OrigResponseMessage,
                CommandStatus = response.ResultData.CommandStatus,
                SaleID = response.ResultData.SaleID,
            };
        }
    }
}
