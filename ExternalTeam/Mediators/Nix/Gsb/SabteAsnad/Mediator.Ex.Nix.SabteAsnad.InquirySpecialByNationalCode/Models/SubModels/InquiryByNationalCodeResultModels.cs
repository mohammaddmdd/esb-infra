using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAsnad.InquirySpecialByNationalCode.Models.SubModels
{
    public class InquiryByNationalCodeResult
    {
        [JsonProperty("Address")]
        public string Address { get; set; }

        [JsonProperty("BankRuptcyDate")]
        public string BankRuptcyDate { get; set; }

        [JsonProperty("BranchList")]
        public string BranchList { get; set; }

        [JsonProperty("BreakUpDate")]
        public string BreakUpDate { get; set; }

        [JsonProperty("EstablishmentDate")]
        public string EstablishmentDate { get; set; }

        [JsonProperty("FollowUpNo")]
        public string FollowUpNo { get; set; }

        [JsonProperty("IsBankRupt")]
        public string IsBankRupt { get; set; }

        [JsonProperty("IsBranch")]
        public string IsBranch { get; set; }

        [JsonProperty("IsBreakUp")]
        public string IsBreakUp { get; set; }

        [JsonProperty("IsSettle")]
        public string IsSettle { get; set; }

        [JsonProperty("IsSuspention")]
        public string IsSuspention { get; set; }

        [JsonProperty("IsTaxRestricted")]
        public string IsTaxRestricted { get; set; }

        [JsonProperty("JSONRseult")]
        public string JsonResult { get; set; }

        [JsonProperty("LastChangeDate")]
        public string LastChangeDate { get; set; }

        [JsonProperty("LegalPersonType")]
        public string LegalPersonType { get; set; }

        [JsonProperty("LegalPersonTypeId")]
        public string LegalPersonTypeId { get; set; }

        [JsonProperty("LicenseDate")]
        public string LicenseDate { get; set; }

        [JsonProperty("LicenseNumber")]
        public string LicenseNumber { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }

        [JsonProperty("Name")]
        public string Name { get; set; }

        [JsonProperty("NationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("ObjectState")]
        public string ObjectState { get; set; }

        [JsonProperty("ParentLegalPerson")]
        public string ParentLegalPerson { get; set; }

        [JsonProperty("PostCode")]
        public string PostCode { get; set; }

        [JsonProperty("RegisterDate")]        
        public string RegisterDate { get; set; }
        
        [JsonProperty("RegisterNumber")]
        public string RegisterNumber { get; set; }

        [JsonProperty("RegisterUnit")]
        public string RegisterUnit { get; set; }

        [JsonProperty("Residency")]
        public string Residency { get; set; }

        [JsonProperty("ReviewTypeID")]
        public string ReviewTypeID { get; set; }

        [JsonProperty("ReviewTypeState")]
        public string ReviewTypeState { get; set; }

        [JsonProperty("ReviewTypeTitle")]
        public string ReviewTypeTitle { get; set; }

        [JsonProperty("SettleDate")]
        public string SettleDate { get; set; }
        
        [JsonProperty("State")]
        public string State { get; set; }

        [JsonProperty("Successful")]
        public string Successful { get; set; }

        [JsonProperty("TaxRestrictDate")]
        public string TaxRestrictDate { get; set; }

        [JsonProperty("UnitId")]
        public string UnitId { get; set; }

        [JsonProperty("serviceStatus")]
        public List<ServiceStatus> ServiceStatus { get; set; }
    }
}
