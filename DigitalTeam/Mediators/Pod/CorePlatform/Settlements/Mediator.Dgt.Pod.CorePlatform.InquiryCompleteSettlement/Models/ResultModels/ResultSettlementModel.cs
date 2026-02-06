using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Helpers;
using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResultModels
{
    public class ResultSettlement
    {
        #region Properties With JsonIgnore

        [JsonIgnore]
        public long? Id { get; set; }

        [JsonIgnore]
        public string RequestDate { get; set; }

        [JsonIgnore]
        public ResultCustomerProfile CustomerProfile { get; set; }

        [JsonIgnore]
        public ResultBusinessSoft BusinessSoft { get; set; }

        [JsonIgnore]
        public ResultGuild Guild { get; set; }

        [JsonIgnore]
        public string SettleDate { get; set; }

        [JsonIgnore]
        public List<ResultCustomerAmount> CustomerAmounts { get; set; }

        [JsonIgnore]
        public ResultCurrency Currency { get; set; }

        [JsonIgnore]
        public string ToolCode { get; set; }

        [JsonIgnore]
        public string ToolId { get; set; }

        [JsonIgnore]
        public string Wallet { get; set; }

        [JsonIgnore]
        public ResultWalletCurrency WalletCurrency { get; set; }

        [JsonIgnore]
        public string UniqueId { get; set; }

        [JsonIgnore]
        public bool? Instant { get; set; }

        [JsonIgnore]
        public List<long?> InvoiceIds { get; set; }

        [JsonIgnore]
        public string PaymentId { get; set; }

        [JsonIgnore]
        public string WithdrawPaymentId { get; set; }

        [JsonIgnore]
        public ResultCaller Caller { get; set; }

        #endregion

        public decimal? Amount { get; set; }

        public string Status { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string ReferenceId { get; set; }

        public List<ResultSettlementLog> SettlementLogs { get; set; }

        public string Description { get; set; }

        public string SendToBankDate { get; set; }

        public string CancelDate { get; set; }

        public string DoneDate { get; set; }

        public string TransactionId { get; set; }

        public string TransactionDate { get; set; }

        public string RecieverName { get; set; }

        public string RecieverLastName { get; set; }

        public string DestinationToolId { get; set; }

        public long? SettlementId { get; set; }

        public string PasargadCustomerNumber { get; set; }

        public long? DocumentItemId { get; set; }

        public string ReturnDepositNumber { get; set; }

        public static ResultSettlement Create(ResponseSettlement data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultSettlement()
            {
                Amount = data.Amount,
                DestinationToolId = data.ToolId,
                SettlementId = data.Id,
                Description = data.Description,
                Status = data.Status,
                ReferenceId = data.ReferenceId,
                FirstName = data.CustomerProfileSrv?.FirstName,
                LastName = data.CustomerProfileSrv?.LastName,
                RecieverName = data.FirstName,
                RecieverLastName = data.LastName,
                PasargadCustomerNumber = data.CustomerProfileSrv?.PasargadCustomerNumber,
                TransactionId = data.UniqueId,
                //TransactionId = data.EsbRequestTransactionId, 
                ReturnDepositNumber = data.ReturnDepositNumber,
                DocumentItemId = data.DocumentItemId,
                TransactionDate = data.SettleDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                SendToBankDate = data.SendToBankDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                DoneDate = data.DoneDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                CancelDate = data.CancelDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                SettlementLogs = data.SettlementLogSrvs?.Select(x => ResultSettlementLog.Create(x, logger)).ToList()
            };
        }
    }
}