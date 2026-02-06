using Newtonsoft.Json;

namespace Mediator.Proxy.SabteAsnad.InquirySpecialByNationalCode.Models
{
    public class InquirySpecialByNationalCodeResult
    {
        public string Address { get; set; }
        public string BankRuptcyDate { get; set; }
        public string BranchList { get; set; }
        public string BreakUpDate { get; set; }
        public string EstablishmentDate { get; set; }
        public string FollowUpNo { get; set; }
        public string IsBankRupt { get; set; }
        public string IsBranch { get; set; }
        public string IsBreakUp { get; set; }
        public string IsSettle { get; set; }
        public string IsSuspention { get; set; }
        public string IsTaxRestricted { get; set; }
        public string JSONRseult { get; set; }
        public string LastChangeDate { get; set; }
        public string LegalPersonType { get; set; }
        public string LegalPersonTypeId { get; set; }
        public string LicenseDate { get; set; }
        public string LicenseNumber { get; set; }
        public string Message { get; set; }
        public string Name { get; set; }
        public string NationalCode { get; set; }
        public string ParentLegalPerson { get; set; }
        public string RegisterDate { get; set; }
        public string RegisterNumber { get; set; }
        public string RegisterUnit { get; set; }
        public string Residency { get; set; }
        public string ReviewTypeID { get; set; }
        public string ReviewTypeState { get; set; }
        public string ReviewTypeTitle { get; set; }
        public string SettleDate { get; set; }
        public string State { get; set; }
        public string Successful { get; set; }
        public string TaxRestrictDate { get; set; }
        public string UnitId { get; set; }
        public string PostCode { get; set; }
    }

    public class NixResultData : InquirySpecialByNationalCodeResult
    {
        [JsonProperty("JsonResult")]
        public new string JsonResult { get; set; }

        [JsonProperty("PostCode")]
        public string PostCode { get; set; }
    }

    public class EsbResultData
    {
        public string Address { get; set; }
        public string BankRuptcyDate { get; set; }
        public string BranchList { get; set; }
        public string BreakUpDate { get; set; }
        public string EstablishmentDate { get; set; }
        public string FollowUpNo { get; set; }
        public string IsBankRupt { get; set; }
        public string IsBranch { get; set; }
        public string IsBreakUp { get; set; }
        public string IsSettle { get; set; }
        public string IsSuspention { get; set; }
        public string IsTaxRestricted { get; set; }
        public string JSONRseult { get; set; }
        public string LastChangeDate { get; set; }
        public string LegalPersonType { get; set; }
        public string LegalPersonTypeId { get; set; }
        public string LicenseDate { get; set; }
        public string LicenseNumber { get; set; }
        public string Message { get; set; }
        public string Name { get; set; }
        public string NationalCode { get; set; }
        public string ParentLegalPerson { get; set; }
        public string RegisterDate { get; set; }
        public string RegisterNumber { get; set; }
        public string RegisterUnit { get; set; }
        public string Residency { get; set; }
        public string ReviewTypeID { get; set; }
        public string ReviewTypeState { get; set; }
        public string ReviewTypeTitle { get; set; }
        public string SettleDate { get; set; }
        public string State { get; set; }
        public string Successful { get; set; }
        public string TaxRestrictDate { get; set; }
        public string UnitId { get; set; }
        public string PostCode { get; set; }

        public static EsbResultData Create(InquirySpecialByNationalCodeResult response, bool changeState = false)
        {
            return new EsbResultData
            {
                UnitId = response.UnitId,
                TaxRestrictDate = response.TaxRestrictDate,
                Successful = response.Successful,
                Address = response.Address,
                BankRuptcyDate = response.BankRuptcyDate,
                BranchList = response.BranchList,
                BreakUpDate = response.BreakUpDate,
                EstablishmentDate = response.EstablishmentDate,
                FollowUpNo = response.FollowUpNo,
                IsBankRupt = response.IsBankRupt,
                IsBranch = response.IsBranch,
                IsBreakUp = response.IsBreakUp,
                IsSettle = response. IsSettle,
                IsSuspention = response.IsSuspention,
                IsTaxRestricted = response.IsTaxRestricted,
                JSONRseult = response.JSONRseult,
                LastChangeDate = response.LastChangeDate,
                LegalPersonType = response.LegalPersonType,
                LegalPersonTypeId = response.LegalPersonTypeId,
                LicenseDate = response.LicenseDate,
                LicenseNumber = response.LicenseNumber,
                Message = response.Message,
                Name = response.Name,
                NationalCode = response.NationalCode,
                ParentLegalPerson = response.ParentLegalPerson,
                RegisterDate = response.RegisterDate,
                RegisterNumber = response.RegisterNumber,
                RegisterUnit = response.RegisterUnit,
                Residency = response.Residency,
                ReviewTypeID = response.ReviewTypeID,
                ReviewTypeState = response.ReviewTypeState,
                ReviewTypeTitle = response.ReviewTypeTitle,
                SettleDate = response.SettleDate,
                State = !changeState && response.State == "معتبر" ? "فعال" : response.State,
                PostCode = response.PostCode,
            };
        }

        public static EsbResultData Create(NixResultData response)
        {
            return new EsbResultData
            {
                UnitId = response.UnitId,
                TaxRestrictDate = response.TaxRestrictDate,
                Successful = response.Successful,
                Address = response.Address,
                BankRuptcyDate = response.BankRuptcyDate,
                BranchList = response.BranchList,
                BreakUpDate = response.BreakUpDate,
                EstablishmentDate = response.EstablishmentDate,
                FollowUpNo = response.FollowUpNo,
                IsBankRupt = response.IsBankRupt,
                IsBranch = response.IsBranch,
                IsBreakUp = response.IsBreakUp,
                IsSettle = response.IsSettle,
                IsSuspention = response.IsSuspention,
                IsTaxRestricted = response.IsTaxRestricted,
                JSONRseult = response.JsonResult,
                LastChangeDate = response.LastChangeDate,
                LegalPersonType = response.LegalPersonType,
                LegalPersonTypeId = response.LegalPersonTypeId,
                LicenseDate = response.LicenseDate,
                LicenseNumber = response.LicenseNumber,
                Message = response.Message,
                Name = response.Name,
                NationalCode = response.NationalCode,
                ParentLegalPerson = response.ParentLegalPerson,
                RegisterDate = response.RegisterDate,
                RegisterNumber = response.RegisterNumber,
                RegisterUnit = response.RegisterUnit,
                Residency = response.Residency,
                ReviewTypeID = response.ReviewTypeID,
                ReviewTypeState = response.ReviewTypeState,
                ReviewTypeTitle = response.ReviewTypeTitle,
                SettleDate = response.SettleDate,
                State = response.State == "معتبر" ? "فعال" : response.State,
                PostCode = response.PostCode,
            };
        }
    }    
}
