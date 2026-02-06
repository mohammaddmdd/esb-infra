using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.SearchDDMandate.Models
{
    public class ResultData
    {
        public string MandateRequestId { get; set; }
        public string CustomerType { get; set; }
        public string RegisterBranchCode { get; set; }
        public string ExpireDate { get; set; }
        public string RegisterDate { get; set; }
        public string ActiveDate { get; set; }
        public string CreditorAddress { get; set; }
        public string CreditorBranchCode { get; set; }
        public string CreditorEmailAddress { get; set; }
        public string CreditorIban { get; set; }
        public string CreditorId { get; set; }
        public string CreditorMobileNumber { get; set; }
        public string CreditorName { get; set; }
        public string CreditorNationalCode { get; set; }
        public string CreditorPostalCode { get; set; }
        public string CreditorRegistrationNo { get; set; }
        public string CustomerNumber { get; set; }
        public string RemainingAmountDepositNumber { get; set; }
        public string DebtorAddress { get; set; }
        public string DebtorBranchCode { get; set; }
        public string DebtorEmailAddress { get; set; }
        public string DebtorIban { get; set; }
        public string DebtorNationalCode { get; set; }
        public string DebtorMobileNumber { get; set; }
        public string DebtorName { get; set; }
        public string DebtorPostalCode { get; set; }
        public string DebtorRegistrationNo { get; set; }
        public string MaxAmount { get; set; }
        public string ReferredDocDate { get; set; }
        public string ReferredDocNo { get; set; }
        public string CreditorBankName { get; set; }
        public string DebtorBankName { get; set; }
        public string DebtorNationality { get; set; }
        public string CreditorNationality { get; set; }
        public string Period { get; set; }
        public string PersianMandateType { get; set; }
        public string MandateType { get; set; }
        public string PersianReferredDocType { get; set; }
        public string ReferredDocType { get; set; }
        public string PersianState { get; set; }
        public string State { get; set; }
    }
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }
        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = responseModel.DdcoMandateSearchResult?.DDMandateSearchResult
                .Select(item => new ResultData
                {
                    MandateRequestId = item.MandateRequestId,
                    CustomerType = item.CustomerType,
                    RegisterBranchCode = item.RegisterBranchCode,
                    ExpireDate = item.ExpireDate,
                    RegisterDate = item.RegisterDate,
                    ActiveDate = item.ActiveDate,
                    CreditorAddress = item.CreditorAddress,
                    CreditorBranchCode = item.CreditorBranchCode,
                    CreditorEmailAddress = item.CreditorEmailAddress,
                    CreditorIban = item.CreditorIban,
                    CreditorId = item.CreditorId,
                    CreditorMobileNumber = item.CreditorMobileNumber,
                    CreditorName = item.CreditorName,
                    CreditorNationalCode = item.CreditorNationalCode,
                    CreditorPostalCode = item.CreditorPostalCode,
                    CreditorRegistrationNo = item.CreditorRegistrationNo,
                    CustomerNumber = item.CustomerNumber,
                    RemainingAmountDepositNumber = item.RemainingAmountDepositNumber,
                    DebtorAddress = item.DebtorAddress,
                    DebtorBranchCode = item.DebtorBranchCode,
                    DebtorEmailAddress = item.DebtorEmailAddress,
                    DebtorIban = item.DebtorIban,
                    DebtorNationalCode = item.DebtorNationalCode,
                    DebtorMobileNumber = item.DebtorMobileNumber,
                    DebtorName = item.DebtorName,
                    DebtorPostalCode = item.DebtorPostalCode,
                    DebtorRegistrationNo = item.DebtorRegistrationNo,
                    MaxAmount = item.MaxAmount,
                    ReferredDocDate = item.ReferredDocDate,
                    ReferredDocNo = item.ReferredDocNo,
                    CreditorBankName = item.CreditorBankName,
                    DebtorBankName = item.DebtorBankName,
                    DebtorNationality = item.DebtorNationality,
                    CreditorNationality = item.CreditorNationality,
                    Period = item.Period,
                    PersianMandateType = item.PersianMandateType,
                    MandateType = item.MandateType,
                    PersianReferredDocType = item.PersianReferredDocType,
                    ReferredDocType = item.ReferredDocType,
                    PersianState = item.PersianState,
                    State = item.State
                })
                .ToList()
            };
        }
    }

}