using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Mediator.Proxy.SabteAsnad.InquirySpecialByName.Models.SubModels
{
    public class ResultData
    {
        public string EstablishmentDate { get; set; }

        public string Address { get; set; }

        public string RegisterDate { get; set; }

        public string FollowUpNo { get; set; }

        public string Successful { get; set; }

        public string IsTaxRestricted { get; set; }

        public string Name { get; set; }

        public string RegisterNumber { get; set; }

        public string IsBankRupt { get; set; }

        public string State { get; set; }

        public string LastChangeDate { get; set; }

        public string NationalCode { get; set; }

        public string ReviewTypeState { get; set; }

        public string IsBranch { get; set; }

        public string IsBreakUp { get; set; }

        public string PostCode { get; set; }

        public string IsSettle { get; set; }

        public string IsSuspention { get; set; }

        public string BankRuptcyDate { get; set; }

        public string BranchList { get; set; }

        public string BreakUpDate { get; set; }

        public string LegalPersonType { get; set; }

        public string LegalPersonTypeId { get; set; }

        public string LicenseDate { get; set; }

        public string LicenseNumber { get; set; }

        public string Message { get; set; }

        public string ParentLegalPerson { get; set; }

        public string RegisterUnit { get; set; }

        public string Residency { get; set; }

        public string ReviewTypeID { get; set; }

        public string ReviewTypeTitle { get; set; }

        public string SettleDate { get; set; }

        public string TaxRestrictDate { get; set; }

        public string UnitId { get; set; }

        public string JSONRseult { get; set; }
    }
    
    public class NixResultData : ResultData
    {
        [JsonProperty("JsonResult")]
        public new string JsonResult { get; set; }
    }

    public class EsbResultData
    {
        public string EstablishmentDate { get; set; }

        public string Address { get; set; }

        public string RegisterDate { get; set; }

        public string FollowUpNo { get; set; }

        public string Successful { get; set; }

        public string IsTaxRestricted { get; set; }

        public string Name { get; set; }

        public string RegisterNumber { get; set; }

        public string IsBankRupt { get; set; }

        public string State { get; set; }

        public string LastChangeDate { get; set; }

        public string NationalCode { get; set; }

        public string ReviewTypeState { get; set; }

        public string IsBranch { get; set; }

        public string IsBreakUp { get; set; }

        public string PostCode { get; set; }

        public string IsSettle { get; set; }

        public string IsSuspention { get; set; }

        public string BankRuptcyDate { get; set; }

        public string BranchList { get; set; }

        public string BreakUpDate { get; set; }

        public string LegalPersonType { get; set; }

        public string LegalPersonTypeId { get; set; }

        public string LicenseDate { get; set; }

        public string LicenseNumber { get; set; }

        public string Message { get; set; }

        public string ParentLegalPerson { get; set; }

        public string RegisterUnit { get; set; }

        public string Residency { get; set; }

        public string ReviewTypeID { get; set; }

        public string ReviewTypeTitle { get; set; }

        public string SettleDate { get; set; }

        public string TaxRestrictDate { get; set; }

        public string UnitId { get; set; }

        public string JSONRseult { get; set; }

        public static EsbResultData Create(NixResultData nixResultData)
        {
            return new EsbResultData
            {
                Address = nixResultData.Address,
                BankRuptcyDate = nixResultData.BankRuptcyDate,
                BranchList = nixResultData.BranchList,
                BreakUpDate = nixResultData.BreakUpDate,
                EstablishmentDate = nixResultData.EstablishmentDate,
                FollowUpNo = nixResultData.FollowUpNo,
                IsBankRupt = nixResultData.IsBankRupt,
                IsBranch = nixResultData.IsBranch,
                IsBreakUp = nixResultData.IsBreakUp,
                IsSettle = nixResultData.IsSettle,
                IsSuspention = nixResultData.IsSuspention,
                IsTaxRestricted = nixResultData.IsTaxRestricted,
                JSONRseult = nixResultData.JsonResult,
                LastChangeDate = nixResultData.LastChangeDate,
                LegalPersonType = nixResultData.LegalPersonType,
                LegalPersonTypeId = nixResultData.LegalPersonTypeId,
                LicenseDate = nixResultData.LicenseDate,
                LicenseNumber = nixResultData.LicenseNumber,
                Message = nixResultData.Message,
                Name = nixResultData.Name,
                NationalCode = nixResultData.NationalCode,
                ParentLegalPerson = nixResultData.ParentLegalPerson,
                PostCode = nixResultData.PostCode,
                RegisterDate = nixResultData.RegisterDate,
                RegisterNumber = nixResultData.RegisterNumber,
                RegisterUnit = nixResultData.RegisterUnit,
                Residency = nixResultData.Residency,
                ReviewTypeID = nixResultData.ReviewTypeID,
                ReviewTypeState = nixResultData.ReviewTypeState,
                ReviewTypeTitle = nixResultData.ReviewTypeTitle,
                SettleDate = nixResultData.SettleDate,
                State = nixResultData.State,
                Successful = nixResultData.Successful,
                TaxRestrictDate = nixResultData.TaxRestrictDate,
                UnitId = nixResultData.UnitId                
            };
        }
    }
}
