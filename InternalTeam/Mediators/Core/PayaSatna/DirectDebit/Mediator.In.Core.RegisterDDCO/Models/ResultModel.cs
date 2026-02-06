using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.RegisterDDCO.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }

        public static string Set(Message message, RegisterDDCOServiceVO responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = Result.Set(responseModel),
            }.ToJson();
        }
    }

    public class Result
    {
        public string EndToEndId { get; set; }
        public string CreditorName { get; set; }
        public string CreditorBank { get; set; }
        public string CreditorId { get; set; }
        public string CreditorIban { get; set; }
        public string CreditorBranchId { get; set; }
        public string DebtorBank { get; set; }
        public string DebtorName { get; set; }
        public string DebtorId { get; set; }
        public string DebtorIban { get; set; }
        public string DebtorBranchId { get; set; }
        public string Amount { get; set; }
        public string RequestCollectionDate { get; set; }
        public string TransferMoneyBillNumber { get; set; }
        public string Currency { get; set; }
        public string PreNotificationDate { get; set; }
        public string PreNotificationId { get; set; }
        public string PurposeCode { get; set; }
        public string ReferredDocNumber { get; set; }
        public string AdditionalInformation { get; set; }
        public string State { get; set; }
        public string MandateRequestId { get; set; }
        public string MaxAmount { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }

        public static Result Set(RegisterDDCOServiceVO responseModel)
        {
            return responseModel == null ? null : new Result
            {
                EndToEndId = responseModel.EndToEndId,
                CreditorName = responseModel.CreditorName,
                CreditorBank = responseModel.CreditorBank,
                CreditorId = responseModel.CreditorId,
                CreditorIban = responseModel.CreditorIban,
                CreditorBranchId = responseModel.CreditorBranchId,
                DebtorBank = responseModel.DebtorBank,
                DebtorName = responseModel.DebtorName,
                DebtorId = responseModel.DebtorId,
                DebtorIban = responseModel.DebtorIban,
                DebtorBranchId = responseModel.DebtorBranchId,
                Amount = responseModel.Amount,
                RequestCollectionDate = responseModel.RequestCollectionDate,
                TransferMoneyBillNumber = responseModel.TransferMoneyBillNumber,
                Currency = responseModel.Currency,
                PreNotificationDate = responseModel.PreNotificationDate,
                PreNotificationId = responseModel.PreNotificationId,
                PurposeCode = responseModel.PurposeCode,
                ReferredDocNumber = responseModel.ReferredDocNumber,
                AdditionalInformation = responseModel.AdditionalInformation,
                State = responseModel.State,
                MandateRequestId = responseModel.MandateRequestId,
                MaxAmount = responseModel.MaxAmount,
                FromDate = responseModel.FromDate,
                ToDate = responseModel.ToDate
            };
        }
    }
}
