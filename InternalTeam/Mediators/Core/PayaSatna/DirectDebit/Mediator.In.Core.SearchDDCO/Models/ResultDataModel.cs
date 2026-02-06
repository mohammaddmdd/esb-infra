using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.SearchDDCO.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null || responseModel.DdcoSearchResult == null || responseModel.DdcoSearchResult.DDCOSearchResult == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = responseModel.DdcoSearchResult.DDCOSearchResult
                .Select(item => new ResultData
                {
                    MessageId = item.MessageId,
                    TransactionIdentification = item.TransactionIdentification,
                    EndToEndId = item.EndToEndId,
                    CreditorName = item.CreditorName,
                    CreditorBank = item.CreditorBank,
                    CreditorIban = item.CreditorIban,
                    CreditorId = item.CreditorId,
                    CreditorBranchCode = item.CreditorBranchCode,
                    DebtorName = item.DebtorName,
                    DebtorBank = item.DebtorBank,
                    DebtorIban = item.DebtorIban,
                    DebtorId = item.DebtorId,
                    DebtorBranchCode = item.DebtorBranchCode,
                    Amount = item.Amount,
                    RequestCollectionDate = item.RequestCollectionDate,
                    TransferMoneyBillNumber = item.TransferMoneyBillNumber,
                    Currency = item.Currency,
                    PreNotificationDate = item.PreNotificationDate,
                    PreNotificationId = item.PreNotificationId,
                    PurposeCode = item.PurposeCode,
                    ReferredDocNumber = item.ReferredDocNumber,
                    AdditionalInformation = item.AdditionalInformation,
                    DueDate = item.DueDate,
                    DueTime = item.DueTime,
                    FileUniqueIdentifier = item.FileUniqueIdentifier,
                    RegisterBranch = item.RegisterBranch,
                    RegisterDate = item.RegisterDate,
                    State = item.State,
                    MandateRequestId = item.MandateRequestId,
                    CustomerNumber = item.CustomerNumber,
                    PersianPurposeCode = item.PersianPurposeCode,
                    PersianState = item.PersianState,
                })
                .ToList()
            };
        }
    }

    public class ResultData
    {
        public string Amount { get; set; }
        public string DebtorIban { get; set; }
        public string EndToEndId { get; set; }
        public string State { get; set; }
        public string CustomerNumber { get; set; }
        public string CreditorIban { get; set; }
        public string DueDate { get; set; }
        public string DueTime { get; set; }
        public string FileUniqueIdentifier { get; set; }
        public string PreNotificationDate { get; set; }
        public string RegisterBranch { get; set; }
        public string CreditorBranchCode { get; set; }
        public string CreditorId { get; set; }
        public string CreditorName { get; set; }
        public string DebtorBranchCode { get; set; }
        public string DebtorId { get; set; }
        public string DebtorName { get; set; }
        public string PreNotificationId { get; set; }
        public string ReferredDocNumber { get; set; }
        public string RegisterDate { get; set; }
        public string RequestCollectionDate { get; set; }
        public string TransactionIdentification { get; set; }
        public string TransferMoneyBillNumber { get; set; }
        public string CreditorBank { get; set; }
        public string DebtorBank { get; set; }
        public string PurposeCode { get; set; }
        public string MessageId { get; set; }
        public string Currency { get; set; }
        public string AdditionalInformation { get; set; }
        public string MandateRequestId { get; set; }
        public string PersianPurposeCode { get; set; }
        public string PersianState { get; set; }
    }
}