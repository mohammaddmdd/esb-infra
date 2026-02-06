using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.ViewDDCOInfo.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static string Set(bool isSuccess, string message, int rsCode, DDCOViewInfoVO responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = responseModel == null ? null : ResultData.Set(responseModel),
            }.ToJson();
        }
    }

    public class ResultData
    {
        public string MessageId { get; set; }
        public string TransactionIdentification { get; set; }
        public string EndToEndId { get; set; }
        public string CreditorName { get; set; }
        public string CreditorBank { get; set; }
        public string CreditorIban { get; set; }
        public string CreditorId { get; set; }
        public string CreditorBranchId { get; set; }
        public string DebtorName { get; set; }
        public string DebtorBank { get; set; }
        public string DebtorIban { get; set; }
        public string DebtorId { get; set; }
        public string DebtorBranchId { get; set; }
        public string Amount { get; set; }
        public string RequestCollectionDate { get; set; }
        public string TransferMoneyBillNumber { get; set; }
        public string Currency { get; set; }
        public string PreNotificationDate { get; set; }
        public string PreNotificationId { get; set; }
        public string PurposeCode { get; set; }
        public string ReferreDocNumber { get; set; }
        public string AdditionalInformation { get; set; }
        public string DueDate { get; set; }
        public string DueTime { get; set; }
        public string State { get; set; }
        public string MandateRequestId { get; set; }
        public string TransactionCode { get; set; }

        public static ResultData Set(DDCOViewInfoVO responseModel)
        {
            return new ResultData
            {
                MessageId = responseModel.MessageId,
                TransactionIdentification = responseModel.TransactionIdentification,
                EndToEndId = responseModel.EndToEndId,
                CreditorName = responseModel.CreditorName,
                CreditorBank = responseModel.CreditorBank,
                CreditorIban = responseModel.CreditorIban,
                CreditorId = responseModel.CreditorId,
                CreditorBranchId = responseModel.CreditorBranchId,
                DebtorName = responseModel.DebtorName,
                DebtorBank = responseModel.DebtorBank,
                DebtorIban = responseModel.DebtorIban,
                DebtorId = responseModel.DebtorId,
                DebtorBranchId = responseModel.DebtorBranchId,
                Amount = responseModel.Amount,
                RequestCollectionDate = responseModel.RequestCollectionDate,
                TransferMoneyBillNumber = responseModel.TransferMoneyBillNumber,
                Currency = responseModel.Currency,
                PreNotificationDate = responseModel.PreNotificationDate,
                PreNotificationId = responseModel.PreNotificationId,
                PurposeCode = responseModel.PurposeCode,
                ReferreDocNumber = responseModel.ReferredDocNumber,
                AdditionalInformation = responseModel.AdditionalInformation,
                DueDate = responseModel.DueDate,
                DueTime = responseModel.DueTime,
                State = responseModel.State,
                MandateRequestId = responseModel.MandateRequestId,
                TransactionCode = responseModel.TransactionCode
            };
        }
    }
}
