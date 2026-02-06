using Mediator.Ipg.GetVoucher.Helpers;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;

namespace Mediator.Ipg.GetVoucher.Models
{
    public class ChargeCardTransaction : TransactionObject
    {
        public string MaskCardNumber { get; set; }

        public string EncryptCardNumber { get; set; }

        public string HashCardNumber { get; set; }

        public string Email { get; set; }

        public string ClientIP { get; set; }

        public int? DestCommandID { get; set; }

        public string Terminal { get; set; }

        public int? MerchantCode { get; set; }

        public int? TerminalCode { get; set; }

        public int? VoucherType { get; set; }

        public decimal? CardAmount { get; set; }

        public string Mobile { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public string SeqNumber { get; set; }

        public string SeqCounter { get; set; }

        public string ReferenceNumber { get; set; }

        public DateTime? TransDate { get; set; }

        public DateTime? TransactionDate { get; set; }

        public string CardPin { get; set; }

        public string CardSerial { get; set; }

        public decimal? CardRealAmount { get; set; }

        public string ErrorCode { get; set; }

        public static ChargeCardTransaction Set(InputRequest inputRequest, ILogger logger,string key)
        {
            if(inputRequest == null) return null;

            return new ChargeCardTransaction
            {
                MaskCardNumber = inputRequest.CardNumber.Mask(),
                HashCardNumber = inputRequest.CardNumber.HashSha256(logger),
                EncryptCardNumber = inputRequest.CardNumber.EncryptText(key),
                CardAmount = inputRequest.CardAmount,
                ClientIP = inputRequest.ClientIP,
                DestCommandID = inputRequest.DestCommandID,
                Email=inputRequest.Email,
                Mobile=inputRequest.Mobile,
                Terminal=inputRequest.Terminal,
                TerminalCode=inputRequest.TerminalCode,
                MerchantCode=inputRequest.MerchantCode,
                VoucherType=inputRequest.VoucherType,                
            };
        }
    }
}
