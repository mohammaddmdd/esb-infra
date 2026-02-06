using Newtonsoft.Json;

namespace Test.Unit.Mediators.TopUp.Purchase.Models.SubModels
{
    public class ResultDataTest
    {
        public int? Company { get; set; }

        public string MobileNumber { get; set; }

        public string ReferenceId { get; set; }

        public string ProductId { get; set; }
    }

    #region Ebtekar

    public class EbtekarResultDataTest : ResultDataTest
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EbtekarResultDataTestModel Ebtekar { get; set; }

        internal static EbtekarResultDataTest Create(InputRequestTest inputRequest, ResponseTest response)
        {
            if (inputRequest is null || response?.ResultData is null) return null;

            return new EbtekarResultDataTest
            {
                Company = inputRequest.Company,
                MobileNumber = inputRequest.MobileNumber,
                ReferenceId = inputRequest.ReferenceId,
                ProductId = inputRequest.ProductId,
                Ebtekar = EbtekarResultDataTestModel.Set(response)
            };
        }
    }

    #endregion
}
