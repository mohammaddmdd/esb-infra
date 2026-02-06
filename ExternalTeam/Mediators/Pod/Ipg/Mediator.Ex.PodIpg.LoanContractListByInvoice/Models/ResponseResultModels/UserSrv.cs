using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResponseResultModels
{
    public class UserSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("ssoId")]
        public string SsoId { get; set; }

        [JsonProperty("ssoIssuerCode")]
        public long? SsoIssuerCode { get; set; }

        [JsonProperty("profileImage")]
        public string ProfileImage { get; set; }
    }

    public class CreatorUserSrv : UserSrv
    {
    }

    public class LoanPlanCreatorUserSrv : UserSrv
    {
    }

    public class OwnerUserSrv : UserSrv
    {
    }

    public class CashCardCommissionPayerUserSrv : UserSrv
    {
    }

    public class ContractRelatedUserUserSrv : UserSrv
    {
    }
}
