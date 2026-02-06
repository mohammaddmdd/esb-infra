using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultModels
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
        public string FirstName { get; set; }

        [JsonIgnore]
        public string LastName { get; set; }

        [JsonIgnore]
        public List<ResultSettlementLog> SettlementLogs { get; set; }

        [JsonIgnore]
        public string Wallet { get; set; }

        [JsonIgnore]
        public ResultWalletCurrency WalletCurrency { get; set; }

        [JsonIgnore]
        public string UniqueId { get; set; }

        [JsonIgnore]
        public bool? Instant { get; set; }

        [JsonIgnore]
        public string SendToBankDate { get; set; }

        [JsonIgnore]
        public List<long?> InvoiceIds { get; set; }

        [JsonIgnore]
        public string PaymentId { get; set; }

        [JsonIgnore]
        public string WithdrawPaymentId { get; set; }

        [JsonIgnore]
        public string CancelDate { get; set; }

        [JsonIgnore]
        public ResultCaller Caller { get; set; }

        [JsonIgnore]
        public string DoneDate { get; set; }

        #endregion

        public decimal? Amount { get; set; }

        public string Status { get; set; }

        public string ReferenceId { get; set; }

        public string Description { get; set; }

        public string TransactionId { get; set; }

        public string TransactionDate { get; set; }

        public string RecieverName { get; set; }

        public string RecieverLastName { get; set; }

        public string DestinationToolId { get; set; }

        public long? SettlementId { get; set; }

        public long? DocumentItemId { get; set; }

        public string ReturnDepositNumber { get; set; }

        public static ResultSettlement Create(ResultInquiryAccount data)
        {
            if (data == null)
                return null;

            return new ResultSettlement() { };
        }
    }
}