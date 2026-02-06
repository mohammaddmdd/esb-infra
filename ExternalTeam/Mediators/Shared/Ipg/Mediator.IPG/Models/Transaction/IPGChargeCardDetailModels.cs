using System;
using IPG.Gateway;
using Fanap.IPG.Common;
using Mediator.IPG.Helper;
using System.Globalization;
using IPG.Gateway.SwitchMessages;
using Microsoft.Extensions.Logging;
using Mediator.IPG.Models.InputModels;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.IPG.Models.Transaction
{
    public class IPGChargeCardDetail
    {
        public string TransactionId { get; set; }

        public string ReferenceNumber { get; set; }

        public long? SeqCounter { get; set; }

        public string MerchantCode { get; set; }

        public string TerminalCode { get; set; }                

        public string CardNumber { get; set; }

        public string Pin2 { get; set; }

        public string Cvv2 { get; set; }

        public string ExpireMonth { get; set; }

        public string ExpireYear { get; set; }

        public decimal Amount { get; set; }

        public ulong LoadCard { get; set; }

        public int Count { get; set; }

        public ModernTerminal Terminal { get; set; }

        public UiLanguages Language { get; set; }

        public DateTime TransactionDate { get; set; }

        public string ClientIP { get; set; }

        public string ClientEmail { get; set; }

        public string AppName { get; set; }

        public string ClientMobileNumber { get; set; }

        public int? DestCommandID { get; set; }

        //-------------------------------------- Response
       
        public TransactionKind TransactionType { get; set; }

        public string UnqReferenceNumber { get; set; }

        public int Result { get; set; }

        public string Message { get; set; }

        public string CardPin { get; set; }

        public string CardSerial { get; set; }

        public decimal? CardRealAmount { get; set; }

        public long Company { get; set; }

        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        //--------------------------------------

        public long? SwitchTerminalType { get; set; }

        public long? SwitchOriginalTerminalType { get; set; }

        public string EncryptCardNumber { get; set; }

        public string MaskedCardNumber { get; set; }

        public string HashedCardNumber { get; set; }

        public static IPGChargeCardDetail Set(InputRequestChargeCard inputRequest, ChargeCardMessage outputRequest, ILogger logger, TransactionKind transactionKind, string TDESKey)
        {

            return new IPGChargeCardDetail
            {
                ReferenceNumber = outputRequest.ReferenceNumber,
                TransactionDate = Convert.ToDateTime(outputRequest.TransactionDate, DateTimeFormatInfo.InvariantInfo),
                SeqCounter = outputRequest.SeqCounter,
                CardNumber = inputRequest.CardNumber,
                EncryptCardNumber = Cryptography.EncryptTDES(inputRequest.CardNumber, TDESKey),
                MaskedCardNumber = CommonHelpers.MaskCardNumber(inputRequest.CardNumber),
                HashedCardNumber = CommonHelpers.HashSha256(inputRequest.CardNumber, logger),
                TransactionId = outputRequest.TransactionId,
                TransactionType = transactionKind,
                SwitchTerminalType = outputRequest.TerminalType,
                SwitchOriginalTerminalType = Utility.GetOriginalTerminalType(inputRequest.Terminal),
                ClientEmail = inputRequest.ClientEmail,
                AppName = inputRequest.AppName,
                ClientMobileNumber = inputRequest.ClientMobileNumber,
                Amount = inputRequest.Amount,
                ClientIP = inputRequest.ClientIP,
                DestCommandID = (int)TransactionKind.ChargeCard,                
                MerchantCode = inputRequest.MerchantCode,
                Terminal = inputRequest.Terminal,
                TerminalCode = inputRequest.TerminalCode,
                Pin2 = inputRequest.Pin2,
                Cvv2 = inputRequest.Cvv2,
                ExpireMonth = inputRequest.ExpireMonth,
                ExpireYear = inputRequest.ExpireYear,                                
                Language = inputRequest.Language,
                Company = inputRequest.VoucherType
            };
        }

    }
}
