namespace Mediator.Ex.Nix.SabteAsnad.InquirySpecialByNationalCode.Models.SubModels
{
    public interface IResultData { }

    public class ResultData : IResultData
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

        public string JsonResult { get; set; }

        public string LastChangeDate { get; set; }

        public string LegalPersonType { get; set; }

        public string LegalPersonTypeId { get; set; }

        public string LicenseDate { get; set; }

        public string LicenseNumber { get; set; }

        public string Message { get; set; }

        public string Name { get; set; }

        public string NationalCode { get; set; }

        public string ObjectState { get; set; }

        public string ParentLegalPerson { get; set; }

        public string PostCode { get; set; }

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

        public string TraceId { get; set; }

        public static ResultData Create(InquiryByNationalCodeResult response, string traceId = null)
        {
            if (response is null && string.IsNullOrWhiteSpace(traceId))
                return null;

            return new ResultData
            {
                Address = response?.Address,
                BankRuptcyDate = response?.BankRuptcyDate,
                LastChangeDate = response?.LastChangeDate,
                LegalPersonType = response?.LegalPersonType,
                LegalPersonTypeId = response?.LegalPersonTypeId,
                LicenseDate = response?.LicenseDate,
                LicenseNumber = response?.LicenseNumber,
                BranchList = response?.BranchList,
                ParentLegalPerson = response?.ParentLegalPerson,
                BreakUpDate = response?.BreakUpDate,
                IsBankRupt = response?.IsBankRupt,
                IsBranch = response?.IsBranch,
                IsBreakUp = response?.IsBreakUp,
                IsSettle = response?.IsSettle,
                IsSuspention = response?.IsSuspention,
                IsTaxRestricted = response?.IsTaxRestricted,
                ReviewTypeID = response?.ReviewTypeID,
                RegisterDate = response?.RegisterDate,
                RegisterNumber = response?.RegisterNumber,
                RegisterUnit = response?.RegisterUnit,
                Residency = response?.Residency,
                ReviewTypeState = response?.ReviewTypeState,
                ReviewTypeTitle = response?.ReviewTypeTitle,
                JsonResult = response?.JsonResult,
                EstablishmentDate = response?.EstablishmentDate,
                FollowUpNo = response?.FollowUpNo,
                SettleDate = response?.SettleDate,
                TaxRestrictDate = response?.TaxRestrictDate,
                State = response?.State,
                Message = response?.Message,
                Name = response?.Name,
                NationalCode = response?.NationalCode,
                ObjectState = response?.ObjectState,
                PostCode = response?.PostCode,
                Successful = response?.Successful,
                UnitId = response?.UnitId,
                TraceId = traceId,
            };
        }
    }
}
