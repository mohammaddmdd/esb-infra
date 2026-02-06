using System;
using Mediator.IPG.ChargeCard.SelfCall.Common;

namespace Mediator.IPG.ChargeCard.SelfCall.Models
{
    public class InputRequest
    {
        public string TransactionId { get; set; }

        public long MerchantCode { get; set; }

        public long TerminalCode { get; set; }

        public long VoucherType { get; set; }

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
    }
}
