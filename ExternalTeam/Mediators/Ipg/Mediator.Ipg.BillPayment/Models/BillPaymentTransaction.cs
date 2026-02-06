using Mediator.Ipg.BillPayment.Helper;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ipg.BillPayment.Models
{
    [Serializable]
    public class BillPaymentTransaction : TransactionObject
    {
        public string MaskCardNumber { get; set; }
        public string EncryptCardNumber { get; set; }
        public string HashCardNumber { get; set; }
        public string Email { get; set; }
        public string ClientIP { get; set; }
        public string BillIdentificationArg { get; set; }
        public string PaymentIdentificationArg { get; set; }
        public string TransactionId { get; set; }
        public int? DestCommandID { get; set; }
        public string Terminal { get; set; }
        public int? MerchantCode { get; set; }
        public int? TerminalCode { get; set; }
        public string Mobile { get; set; }
        public bool IsSuccess { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
        public string SeqNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public DateTime? TransDate { get; set; }
        public DateTime? TransactionDate { get; set; }
        public decimal? Amount { get; set; }
        public string Track2 { get; set; }
        public string PinBlock { get; set; }
        public string AppName { get; set; }
        public bool? IsUndefinedBill { get; set; }


        internal static BillPaymentTransaction Set(BillPaymentRequest inputRequest, ILogger logger)
        {
            DateTime.TryParse(inputRequest.TransactionDate, out var transactionDate);
            return new BillPaymentTransaction()
            {
                MaskCardNumber = inputRequest.CardNumber.Mask(),
                HashCardNumber = inputRequest.CardNumber.HashSha256(logger),
                EncryptCardNumber = inputRequest.CardNumber.EncryptText(SystemSettings.RequestManagerOptions.EsbSymmetricKey),
                Email = inputRequest.Email,
                ClientIP = inputRequest.ClientIP,
                BillIdentificationArg = inputRequest.BillIdentificationArg,
                PaymentIdentificationArg = inputRequest.PaymentIdentificationArg,
                TransactionId = inputRequest.TransactionId,
                DestCommandID = inputRequest.DestCommandID,
                Terminal = inputRequest.Terminal,
                MerchantCode = inputRequest.MerchantCode,
                TerminalCode = inputRequest.TerminalCode,
                Mobile = inputRequest.Mobile,
                TransactionDate = !string.IsNullOrEmpty(inputRequest.TransactionDate) ? transactionDate : (DateTime?)null,
                Amount = inputRequest.Amount,
                Track2 = inputRequest.Track2,
                PinBlock = inputRequest.PinBlock,
                AppName = inputRequest.AppName,
                IsUndefinedBill = inputRequest.IsUndefinedBill
            };
        }
    }
}
