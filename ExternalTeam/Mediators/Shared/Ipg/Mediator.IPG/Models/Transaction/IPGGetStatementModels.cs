using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.IPG.Models.InputModels;
using Microsoft.Extensions.Logging;
using IPG.Gateway.SwitchMessages;
using System.Globalization;
using Mediator.IPG.Helper;
using Fanap.IPG.Common;
using IPG.Gateway;
using System;

namespace Mediator.IPG.Models.Transaction
{
    public class IPGGetStatementDetail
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

        public decimal? Amount { get; set; }

        public string AppName { get; set; }

        public string ClientMobileNumber { get; set; }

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

        public static IPGGetStatementDetail Set(InputRequestGetStatement inputRequest, GetStatementMessage outputRequest, ILogger logger, TransactionKind transactionKind, string TDESKey)
        {
            return new IPGGetStatementDetail
            {
                TransactionDate = Convert.ToDateTime(outputRequest.TransactionDate, DateTimeFormatInfo.InvariantInfo),
                SwitchOriginalTerminalType = Utility.GetOriginalTerminalType(inputRequest.Terminal),
                EncryptCardNumber = Cryptography.EncryptTDES(inputRequest.CardNumber, TDESKey),
                HashedCardNumber = CommonHelpers.HashSha256(inputRequest.CardNumber, logger),
                MaskedCardNumber = CommonHelpers.MaskCardNumber(inputRequest.CardNumber),
                ClientMobileNumber = inputRequest.ClientMobileNumber,
                DestCommandID = (int)TransactionKind.GetStatement,
                ReferenceNumber = outputRequest.ReferenceNumber,
                SwitchTerminalType = outputRequest.TerminalType,
                TransactionId = outputRequest.TransactionId,
                MerchantCode = inputRequest.MerchantCode,
                TerminalCode = inputRequest.TerminalCode,
                ExpireMonth = inputRequest.ExpireMonth,
                ClientEmail = inputRequest.ClientEmail,
                SeqCounter = outputRequest.SeqCounter,
                CardNumber = inputRequest.CardNumber,
                ExpireYear = inputRequest.ExpireYear,
                TransactionType = transactionKind,
                ClientIP = inputRequest.ClientIP,
                Terminal = inputRequest.Terminal,
                AppName = inputRequest.AppName,
                Pin2 = inputRequest.Pin2,
                CVV2 = inputRequest.Cvv2,
                Amount = 0,
            };
        }
    }
}
