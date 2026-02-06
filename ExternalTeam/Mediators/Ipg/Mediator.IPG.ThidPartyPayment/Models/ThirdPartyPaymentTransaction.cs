using Mediator.IPG.ThidPartyPayment.Helpers;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.IPG.ThidPartyPayment.Models
{
    [Serializable]
    public class ThirdPartyPaymentTransaction : TransactionObject
    {
        #region properties

        public int MerchantCode { get; set; }
        public int TerminalCode { get; set; }
        public string MaskCardNumber { get; set; }
        public string HashCardNumber { get; set; }
        public string EncryptCardNumber { get; set; }
        public decimal Amount { get; set; }
        public int Company { get; set; }
        public string CompanyName { get; set; }
        public string Email { get; set; }
        public string ClientIP { get; set; }
        public string Terminal { get; set; }
        public string TransactionId { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string AppName { get; set; }
        public string CardHolderMobileNo { get; set; }


        public string ErrorCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        public string SeqNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public DateTime? TransDate { get; set; }


        #endregion

        internal static ThirdPartyPaymentTransaction Create(InputRequest inputRequest, ILogger logger)
        {
            DateTime.TryParse(inputRequest.TransactionDate, out var transactionDate);
            return new ThirdPartyPaymentTransaction()
            {
                MaskCardNumber = inputRequest.CardNumber.Mask(),
                HashCardNumber = inputRequest.CardNumber.HashSha256(logger),
                EncryptCardNumber = inputRequest.CardNumber.EncryptText(SystemSettings.RequestManagerOptions.EsbSymmetricKey),
                Email = inputRequest.Email,
                ClientIP = inputRequest.ClientIP,
                TransactionDate = !string.IsNullOrEmpty(inputRequest.TransactionDate)
                ? transactionDate
                : (DateTime?)null,
                MerchantCode = inputRequest.MerchantCode,
                TerminalCode = inputRequest.TerminalCode,
                CardHolderMobileNo = inputRequest.CardHolderMobileNo,
                AppName = inputRequest.AppName,
                Amount = inputRequest.Amount,
                Company = inputRequest.Company,
                Terminal = inputRequest.Terminal.ToString(),//(int)Enum.Parse(typeof(ModernTerminal), inputRequest.Terminal),
                TransactionId = inputRequest.TransactionId,
            };
        }
    }
}
