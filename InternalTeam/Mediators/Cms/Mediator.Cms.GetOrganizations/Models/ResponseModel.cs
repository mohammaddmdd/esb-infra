using Newtonsoft.Json;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Cms.GetOrganizations.Models
{
    public class Account
    {
        [JsonProperty("accountNumber")]
        public string AccountNumber { get; set; }

        [JsonProperty("accountDesc")]
        public string AccountDesc { get; set; }
    }

    public class OrganizationAccountsVOList
    {
        [JsonProperty("accounts")]
        public List<Account> Accounts { get; set; }

        [JsonProperty("organizationName")]
        public string OrganizationName { get; set; }

        [JsonProperty("customerNumber")]
        public string CustomerNumber { get; set; }

        [JsonProperty("organizationCode")]
        public int OrganizationCode { get; set; }

        [JsonProperty("organizationState")]
        public int OrganizationState { get; set; }
    }
    public class ResponseModel
    {
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }

        [JsonProperty("serviceRsCode")]
        public int ServiceRsCode { get; set; }

        [JsonProperty("organizationAccountsVOList")]
        public List<OrganizationAccountsVOList> OrganizationAccountsVOList { get; set; }
    }
}
