using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.IPG.TransferCardToCard.ShaparakStart
{
    public class IPGRequest
    {
        public string DestinationCardNumber { get; set; }
        public string ClientMobileNumber { get; set; }
        public int ClientData { get; set; }
        public long AuthorizeRefNumber { get; set; }
        public string DesCardName { get; set; }
        public string TransferFromDesc { get; set; }
        public string TransferToDesc { get; set; }
        public string SubAccFrom { get; set; }
        public string SepahTransactionId { get; set; }
        public int MerchantCode { get; set; }
        public int TerminalCode { get; set; }
        public string SourceCardNumber { get; set; }
        public string Pin2 { get; set; }
        public string Cvv2 { get; set; }
        public int ExpireMonth { get; set; }
        public int ExpireYear { get; set; }
        public int Amount { get; set; }
        public TerminalType Terminal { get; set; }
        public string AppName { get; set; }
        public string ClientEmail { get; set; }
        public string ClientIP { get; set; }
        public ulong LoadCard { get; set; }
        public string TransactionId { get; set; }
    }
}
