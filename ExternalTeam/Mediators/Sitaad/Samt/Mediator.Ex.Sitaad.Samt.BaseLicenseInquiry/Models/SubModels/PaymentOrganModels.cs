using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Samt.BaseLicenseInquiry.Models.SubModels
{
    #region Response
    public class PaymentOrgan
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("national_code")]
        public string NationalCode { get; set; }

        [JsonProperty("company")]
        public OrganCompany Company { get; set; }
    }

    #endregion

    #region Result
    public class PaymentOrganResult
    {
        public string Title { get; set; }

        public string NationalCode { get; set; }

        public OrganCompanyResult Company { get; set; }

        public static PaymentOrganResult Create(PaymentOrgan paymentOrgan)
        {
            if (paymentOrgan is null)
                return null;
            return new PaymentOrganResult
            {
                Title = paymentOrgan.Title,
                NationalCode = paymentOrgan.NationalCode,
                Company = OrganCompanyResult.Create(paymentOrgan.Company)
            };
        }
    }
    #endregion
}
