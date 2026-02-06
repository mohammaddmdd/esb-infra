using System;

namespace Mediator.Ex.Wallet.Inquiry.Models
{
    public class Response
    {
        public string RequestNo { get; set; }
        public string WalletAccountNumber { get; set; }
        public string TargetWalletAccountNo { get; set; }
        public string TransactionId { get; set; }
        public string Amount { get; set; }
        public int TransactionType { get; set; }
        public int TransactionState { get; set; }
        public DateTime InsertDate { get; set; }
        public string Description { get; set; }
        public string Message { get; set; }
    }
}
