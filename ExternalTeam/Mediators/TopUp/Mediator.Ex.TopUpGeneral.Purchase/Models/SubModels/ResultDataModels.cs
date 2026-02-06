using Newtonsoft.Json;

namespace Mediator.Ex.TopUpGeneral.Purchase.Models.SubModels
{
    public class ResultData
    {
        public int? Company { get; set; }

        public string MobileNumber { get; set; }

        public string ReferenceId { get; set; }

        public string ProductId { get; set; }
    }

    #region Ebtekar

    public class EbtekarResultData : ResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EbtekarResultDataModel Ebtekar { get; set; }

        public static EbtekarResultData Create(InputRequest inputRequest, EbtekarResponse response)
        {
            if (inputRequest is null || response?.ResultData is null) return null;

            return new EbtekarResultData
            {
                Company = inputRequest.Company,
                MobileNumber = inputRequest.MobileNumber,
                ReferenceId = inputRequest.ReferenceId,
                ProductId = inputRequest.ProductId,
                Ebtekar = EbtekarResultDataModel.Set(response)
            };
        }
    }

    #endregion

    #region Parsian

    public class ParsianResultData : ResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ParsianResultDataModel TopupParsian { get; set; }

        public static ParsianResultData Create(InputRequest inputRequest, ParsianTopupSaleResponse response)
        {
            if (inputRequest is null)
                return null;

            return new ParsianResultData
            {
                Company = inputRequest.Company,
                MobileNumber = inputRequest.MobileNumber,
                ReferenceId = inputRequest.ReferenceId,
                ProductId = inputRequest.ProductId,
                TopupParsian = ParsianResultDataModel.Set(response)
            };
        }
    }

    #endregion
}
