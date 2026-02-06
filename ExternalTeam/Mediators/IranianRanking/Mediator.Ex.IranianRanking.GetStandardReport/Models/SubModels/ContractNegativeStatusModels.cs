using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetStandardReport.Models.SubModels
{
    #region Response
    public class ContractNegativeStatusResponse
    {
        [JsonProperty("contractCode")]
        public string ContractCode { get; set; }

        [JsonProperty("organizationName")]
        public string OrganizationName { get; set; }

        [JsonProperty("organizationType")]
        public string OrganizationType { get; set; }

        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("customerRole")]
        public int? CustomerRole { get; set; }
    }
    #endregion

    #region Result
    public class ContractNegativeStatusResult
    {
        public string ContractCode { get; set; }
        public string OrganizationName { get; set; }
        public string OrganizationType { get; set; }
        public string Date { get; set; }
        public string State { get; set; }
        public int? CustomerRole { get; set; }

        public static ContractNegativeStatusResult Set(ContractNegativeStatusResponse contractNegativeStatusResponse)
        {
            if (contractNegativeStatusResponse is null)
                return null;

            return new ContractNegativeStatusResult()
            {
                ContractCode = contractNegativeStatusResponse.ContractCode,
                CustomerRole = contractNegativeStatusResponse.CustomerRole,
                Date = contractNegativeStatusResponse.Date,
                OrganizationName = contractNegativeStatusResponse.OrganizationName,
                OrganizationType = contractNegativeStatusResponse.OrganizationType,
                State = contractNegativeStatusResponse.State
            };
        }
    }
    #endregion
}
