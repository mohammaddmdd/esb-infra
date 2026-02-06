using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.Ex.Ipg.Charge.TopUpPayment
{
    [Serializable]
    public class ChargeTopupPaymentTransaction : TransactionObject
    {
        public string MaskCardNumber { get; set; }
        public string EncryptCardNumber { get; set; }
        public string HashCardNumber { get; set; }
        public string Email { get; set; }
        public string ClientIP { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string Terminal { get; set; }
        public long? MerchantCode { get; set; }
        public int? TerminalCode { get; set; }
        public string ProductCode { get; set; }
        public int? CardAmount { get; set; }
        public string Mobile { get; set; }
        public string CardHolderMobileNo { get; set; }
        public string AppName { get; set; }
        public int? ChargeCompany { get; set; }
        public string VerifyIndex { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string SeqNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public DateTime? TransDate { get; set; }
        public string UnqReferenceNumber { get; set; }

        internal static ChargeTopupPaymentTransaction Set(RequestModel request, ILogger logger)
        {
            DateTime.TryParse(request.TransactionDate, out var transactionDate);

            return new ChargeTopupPaymentTransaction()
            {
                MaskCardNumber = request.CardNumber.Mask(),
                HashCardNumber = request.CardNumber.HashSha256(logger),
                EncryptCardNumber = request.CardNumber.EncryptText(SystemSettings.RequestManagerOptions.EsbSymmetricKey),
                Email = request.Email,
                ClientIP = request.ClientIP,
                TransactionDate = transactionDate,
                Terminal = request.Terminal,
                MerchantCode = request.MerchantCode,
                TerminalCode = request.TerminalCode,
                ProductCode = request.ProductCode,
                CardAmount = request.CardAmount,
                Mobile = request.Mobile,
                CardHolderMobileNo = request.CardHolderMobileNo,
                AppName = request.AppName,
                ChargeCompany = request.ChargeCompany,
                VerifyIndex = request.VerifyIndex
            };
        }
    }
}
