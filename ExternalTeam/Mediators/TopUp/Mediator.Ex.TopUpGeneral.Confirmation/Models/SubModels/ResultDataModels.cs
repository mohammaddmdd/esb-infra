using Newtonsoft.Json;

namespace Mediator.Ex.TopUpGeneral.Confirmation.Models.SubModels
{
    public class EbtekarResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EbtekarResultDataModel Ebtekar { get; set; }

        public static EbtekarResultData Create(Response response)
        {
            if (response == null) return null;

            return new EbtekarResultData
            {
                Ebtekar = EbtekarResultDataModel.Set(response)
            };
        }
    }

    public class EbtekarResultDataModel
    {
        public string TransactionID { get; set; }
        public string OrigResponseMessage { get; set; }
        public string CommandStatus { get; set; }
        public string SaleID { get; set; }

        internal static EbtekarResultDataModel Set(Response response)
        {
            if (response is null || response.ResultData is null) return null;

            return new EbtekarResultDataModel
            {
                TransactionID = response.ResultData.TransactionID,
                OrigResponseMessage = response.ResultData.OrigResponseMessage,
                CommandStatus = response.ResultData.CommandStatus,
                SaleID = response.ResultData.SaleID,
            };
        }
    }
}
