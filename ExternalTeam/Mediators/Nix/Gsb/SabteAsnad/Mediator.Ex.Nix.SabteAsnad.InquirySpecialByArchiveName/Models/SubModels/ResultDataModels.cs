namespace Mediator.Ex.Nix.SabteAsnad.InquirySpecialByArchiveName.Models.SubModels
{
    public class ResultData
    {
        #region Props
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

        #endregion

        public static ResultData Create(InquirySpecialByArchiveNameResult response, string traceId)
        {
            if (response is null && string.IsNullOrWhiteSpace(traceId))
                return null;

            return new ResultData
            {
                Address = response?.Address,
                BankRuptcyDate = response?.BankRuptcyDate,
                BranchList = response?.BranchList,
                BreakUpDate = response?.BreakUpDate,
                EstablishmentDate = response?.EstablishmentDate,
                FollowUpNo = response?.FollowUpNo,
                IsBankRupt = response?.IsBankRupt,
                IsBranch = response?.IsBranch,
                IsBreakUp = response?.IsBreakUp,
                IsSettle = response?.IsSettle,
                IsSuspention = response?.IsSuspention,
                IsTaxRestricted = response?.IsTaxRestricted,
                JsonResult = response?.JsonResult,
                LastChangeDate = response?.LastChangeDate,
                LegalPersonType = response?.LegalPersonType,
                LegalPersonTypeId = response?.LegalPersonTypeId,
                LicenseDate = response?.LicenseDate,
                LicenseNumber = response?.LicenseNumber,
                Message = response?.Message,
                Name = response?.Name,
                NationalCode = response?.NationalCode,
                ObjectState = response?.ObjectState,
                ParentLegalPerson = response?.ParentLegalPerson,
                PostCode = response?.PostCode,
                RegisterDate = response?.RegisterDate,
                RegisterNumber = response?.RegisterNumber,
                RegisterUnit = response?.RegisterUnit,
                Residency = response?.Residency,
                ReviewTypeID = response?.ReviewTypeID,
                ReviewTypeState = response?.ReviewTypeState,
                ReviewTypeTitle = response?.ReviewTypeTitle,
                SettleDate = response?.SettleDate,
                State = response?.State,
                Successful = response?.Successful,
                TaxRestrictDate = response?.TaxRestrictDate,
                UnitId = response?.UnitId,
                TraceId = traceId
            };
        }
    }
}
