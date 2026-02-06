using Newtonsoft.Json;

namespace Mediator.Ex.TopUpGeneral.Inquiry.Models.SubModels
{
    public class ResultData
    {
        public int? Company { get; set; }
    }

    #region Ebtekar

    public class EbtekarResultData : ResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EbtekarResultDataModel Ebtekar { get; set; }

        public static EbtekarResultData Create(EbtekarResponse response, int inputCompany)
        {
            if (response?.ResultData is null || string.IsNullOrWhiteSpace(response.ResultData.TransactionID)) return null;

            return new EbtekarResultData
            {
                Company = inputCompany,
                Ebtekar = EbtekarResultDataModel.Create(response)
            };
        }
    }

    #endregion

    #region Parsian

    public class ParsianResultData : ResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ParsianResultDataModel TopupParsian { get; set; }

        public static ParsianResultData Create(ParsianResponse response, int inputCompany)
        {
            if (response is null || string.IsNullOrWhiteSpace(response?.TransactionId))
                return null;

            return new ParsianResultData
            {
                Company = inputCompany,
                TopupParsian = ParsianResultDataModel.Create(response)
            };
        }
    }

    #endregion
}
