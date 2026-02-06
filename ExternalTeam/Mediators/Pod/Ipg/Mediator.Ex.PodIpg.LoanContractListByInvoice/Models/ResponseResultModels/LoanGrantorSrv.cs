using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResponseResultModels
{
    public class LoanGrantorSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("business")]
        public LoanGrantorBusinessSoftSrv Business { get; set; }

        [JsonProperty("supplyAmountTypeCode")]
        public string SupplyAmountTypeCode { get; set; }

        [JsonProperty("supplyAmountValue")]
        public string SupplyAmountValue { get; set; }

        [JsonProperty("enable")]
        public bool? Enable { get; set; }

        [JsonProperty("guild")]
        public Guild Guild { get; set; }

        [JsonProperty("interestGuild")]
        public InterestGuild InterestGuild { get; set; }

        [JsonProperty("penaltyGuild")]
        public PenaltyGuild PenaltyGuild { get; set; }
    }   

    public class LoanContractSoftLoanGrantorSrv : LoanGrantorSrv
    {
    }

    public class LoanContractLoanGrantorSrv : LoanGrantorSrv
    {
    }

    #region GuildSrv

    public class GuildSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("imageInfo")]
        public GuildImageInfoSrv ImageInfo { get; set; }

        [JsonProperty("selected")]
        public bool? Selected { get; set; }
    }   

    public class Guild : GuildSrv
    {
    }

    public class InterestGuild : GuildSrv
    {
    }

    public class PenaltyGuild : GuildSrv
    {
    }

    #endregion
}
