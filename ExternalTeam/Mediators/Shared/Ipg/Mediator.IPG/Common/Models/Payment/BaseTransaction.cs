namespace Fanap.IPG.Common.Models.Payment
{
    public class BaseTransaction
    {
        public int MerchantCode { get; set; }
        public int TerminalCode { get; set; }
        public string SourceCardNumber { get; set; }
        public string Pin2 { get; set; }
        public string Cvv2 { get; set; }
        public int ExpireMonth { get; set; }
        public int ExpireYear { get; set; }
        public decimal Amount { get; set; }
        public ModernTerminal Terminal { get; set; }
        public string AppName { get; set; }
        public string ClientEmail { get; set; }   
        public string ClientIP { get; set; }
        public ulong LoadCard { get; set; }
        public string TransactionId { get; set; }
    }
}
