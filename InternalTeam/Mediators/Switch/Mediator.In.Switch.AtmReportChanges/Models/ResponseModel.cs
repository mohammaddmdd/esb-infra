using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.In.Switch.AtmReportChanges.Models
{
    public class ResponseModel
    {
        [JsonProperty("careStatus")]
        public string CareStatus { get; set; }

        [JsonProperty("relocationDate")]
        public string RelocationDate { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("configuration")]
        public string Configuration { get; set; }

        [JsonProperty("contractType")]
        public string ContractType { get; set; }

        [JsonProperty("groupTitle")]
        public string GroupTitle { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("bankName")]
        public string BankName { get; set; }

        [JsonProperty("regionTitle")]
        public string RegionTitle { get; set; }

        [JsonProperty("ownerId")]
        public string OwnerId { get; set; }

        [JsonProperty("enabled")]
        public bool Enabled { get; set; }

        [JsonProperty("ownerName")]
        public string OwnerName { get; set; }

        [JsonProperty("cashClass")]
        public string CashClass { get; set; }

        [JsonProperty("antiSkimmer")]
        public bool AntiSkimmer { get; set; }

        [JsonProperty("atmName")]
        public string AtmName { get; set; }

        [JsonProperty("branchFirstATM")]
        public bool BranchFirstAtm { get; set; }

        [JsonProperty("camera")]
        public string Camera { get; set; }

        [JsonProperty("group")]
        public string Group { get; set; }

        [JsonProperty("serialNumber")]
        public string SerialNumber { get; set; }

        [JsonProperty("devicePlace")]
        public string DevicePlace { get; set; }

        [JsonProperty("ip")]
        public string Ip { get; set; }

        [JsonProperty("installationDate")]
        public string InstallationDate { get; set; }

        [JsonProperty("officeHours")]
        public bool OfficeHours { get; set; }

        [JsonProperty("screenConverter")]
        public string ScreenConverter { get; set; }

        [JsonProperty("producer")]
        public string Producer { get; set; }

        [JsonProperty("atmModel")]
        public string AtmModel { get; set; }

        [JsonProperty("atmAddress")]
        public string AtmAddress { get; set; }

        [JsonProperty("region")]
        public string Region { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("screenConverterString")]
        public string ScreenConverterString { get; set; }
    }
}