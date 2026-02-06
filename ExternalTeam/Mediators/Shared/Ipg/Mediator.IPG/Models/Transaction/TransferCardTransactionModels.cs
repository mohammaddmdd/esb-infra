using Fanap.IPG.Common;
using IPG.CommonLibrary;
using IPG.Gateway;
using IPG.Gateway.SwitchMessages;
using Mediator.IPG.Helper;
using Mediator.IPG.Models.InputModels;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Globalization;

namespace Mediator.IPG.Models.Transaction
{
    public class IPGTransferCardDetail
    {
        public string TransactionId { get; set; }

        public string ReferenceNumber { get; set; }
        
        public DateTime? TransactionDate { get; set; }

        public TransactionKind TransactionType { get; set; }

        public long? SwitchTerminalType { get; set; }

        public long? SwitchOriginalTerminalType { get; set; }        
        
        public string DesCardName { get; set; }
        
        public string MaskDestinationPAN { get; set; }
        
        public string EncryptDestinationPAN { get; set; }
        
        public string HashDestinationPAN { get; set; }               
        
        public int? TransferKind { get; set; }
        
        public string TransferFromDesc { get; set; }
        
        public string TransferToDesc { get; set; }

        public string ClientIp { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public static IPGTransferCardDetail Set(InputRequestTransferCardToCard inputRequest, PayOrderMessage outputRequest, ILogger logger, TransactionKind transactionKind, TransferKind transferKind,string TDESKey)
        {
            return new IPGTransferCardDetail
            {
                TransactionId = outputRequest.TransactionId,
                ReferenceNumber = outputRequest.ReferenceNumber,
                TransactionDate = Convert.ToDateTime(outputRequest.TransactionDate, DateTimeFormatInfo.InvariantInfo),
                TransactionType = transactionKind,
                SwitchTerminalType = outputRequest.TerminalType,
                SwitchOriginalTerminalType = Utility.GetOriginalTerminalType(inputRequest.Terminal),
                EncryptDestinationPAN = Cryptography.EncryptTDES(inputRequest.DestinationCardNumber, TDESKey),
                MaskDestinationPAN = CommonHelpers.MaskCardNumber(inputRequest.DestinationCardNumber),
                HashDestinationPAN = CommonHelpers.HashSha256(inputRequest.DestinationCardNumber, logger),
                TransferKind = (int)transferKind,
                TransferFromDesc= inputRequest.TransferFromDesc,
                TransferToDesc= inputRequest.TransferToDesc,
                DesCardName = inputRequest.DesCardName,
                ClientIp = inputRequest.ClientIP,                
            };
        }
    }
}
