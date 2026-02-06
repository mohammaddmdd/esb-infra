using Newtonsoft.Json;

namespace Mediator.Ex.FavaCar.GetUserRejecttionAdvocacyList.Models.SubModels
{
    public class UserRejectionAdvocacyResponse
    {
        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("datetime")]
        public string Datetime { get; set; }

        [JsonProperty("shabaNumber")]
        public string ShabaNumber { get; set; }

        [JsonProperty("accountNumber")]
        public string AccountNumber { get; set; }
    }

    public class UserRejectionAdvocacyResult
    {
        public string NationalCode { get; set; }

        public string DateTime { get; set; }

        public string ShabaNumber { get; set; }

        public string AccountNumber { get; set; }

        public static UserRejectionAdvocacyResult Create(UserRejectionAdvocacyResponse response)
        {
            if (response == null) 
                return null;

            return new UserRejectionAdvocacyResult
            {
                AccountNumber = response.AccountNumber?.Trim(),
                DateTime = response.Datetime?.Trim(),
                NationalCode = response.NationalCode?.Trim(),
                ShabaNumber = response.ShabaNumber?.Trim()
            };
        }
    }
}
