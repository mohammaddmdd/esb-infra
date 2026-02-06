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
    public class IPGGetBalanceDetail
    {
        public string TransactionId { get; set; }

        public string ReferenceNumber { get; set; }

        public long? SeqCounter { get; set; }

        public string MerchantCode { get; set; }

        public string TerminalCode { get; set; }

        public string CardNumber { get; set; }

        public ModernTerminal Terminal { get; set; }

        public DateTime TransactionDate { get; set; }

        public string ClientIP { get; set; }

        public string ClientEmail { get; set; }

        public string AppName { get; set; }

        public string ClientMobileNumber { get; set; }        

        public decimal? Amount { get; set; }

        public int? DestCommandID { get; set; }

        public string Pin2 { get; set; }

        public string CVV2 { get; set; }

        public string ExpireMonth { get; set; }

        public string ExpireYear { get; set; }

        //-------------------------------------- Response

        public TransactionKind TransactionType { get; set; }

        public string UnqReferenceNumber { get; set; }

        public int Result { get; set; }

        public string Message { get; set; }        

        public string ShivaCode { get; set; }

        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        //--------------------------------------

        public long? SwitchTerminalType { get; set; }

        public long? SwitchOriginalTerminalType { get; set; }

        public string EncryptCardNumber { get; set; }

        public string MaskedCardNumber { get; set; }

        public string HashedCardNumber { get; set; }                             

        public static IPGGetBalanceDetail Set(InputRequestGetBalance inputRequest, GetBalanceMessage outputRequest, ILogger logger, TransactionKind transactionKind, string TDESKey)
        {
            return new IPGGetBalanceDetail
            {
                TransactionId = outputRequest.TransactionId,
                ReferenceNumber = outputRequest.ReferenceNumber,
                TransactionDate = Convert.ToDateTime(outputRequest.TransactionDate, DateTimeFormatInfo.InvariantInfo),
                TransactionType = transactionKind,
                AppName = inputRequest.AppName,
                EncryptCardNumber = Cryptography.EncryptTDES(inputRequest.CardNumber, TDESKey),
                MaskedCardNumber = CommonHelpers.MaskCardNumber(inputRequest.CardNumber),
                HashedCardNumber = CommonHelpers.HashSha256(inputRequest.CardNumber, logger),
                ClientMobileNumber = inputRequest.ClientMobileNumber,
                Amount = inputRequest.Amount,
                CardNumber = inputRequest.CardNumber,
                ClientIP = inputRequest.ClientIP,
                DestCommandID = (int)TransactionKind.GetBalance,
                MerchantCode = inputRequest.MerchantCode,
                SeqCounter = outputRequest.SeqCounter,
                Terminal = inputRequest.Terminal,
                TerminalCode = inputRequest.TerminalCode,               
                SwitchTerminalType = outputRequest.TerminalType,
                SwitchOriginalTerminalType = Utility.GetOriginalTerminalType(inputRequest.Terminal),
                ClientEmail = inputRequest.ClientEmail,                                                             
                Pin2 = inputRequest.Pin2,
                CVV2 = inputRequest.Cvv2,
                ExpireMonth = inputRequest.ExpireMonth,
                ExpireYear = inputRequest.ExpireYear,                
            };
        }
    }
}
