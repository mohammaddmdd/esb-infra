using Mediator.Dgt.ModernBanking.VBank.InquiryInvoiceDepositBroker.Models.ResponseModels;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryInvoiceDepositBroker.Models.ResultModels
{
    public class ResultInvoiceDepositBroker
    {
        public string UniqueId { get; set; }

        public string TransactionDate { get; set; }

        public decimal? DebtorAmount { get; set; }

        public decimal? Amount { get; set; }

        public decimal? CreditorAmount { get; set; }

        public string Description { get; set; }

        public string DocumentNumber { get; set; }

        public string ChequeNumber { get; set; }

        public decimal? TransactionAmount { get; set; }

        public string BranchCode { get; set; }

        public string TransactionCode { get; set; }

        public string FirstNameDestinationAccountHolder { get; set; }

        public string LastNameDestinationAccountHolder { get; set; }

        public string DestinationDepositNumber { get; set; }

        public string SourceDepositNumber { get; set; }

        public string TransferMoneyBillNumber { get; set; }

        public static ResultInvoiceDepositBroker Create(ResponseInvoiceDepositBroker data)
        {
            if (data == null)
                return null;

            return new ResultInvoiceDepositBroker()
            {
                Amount = data.Amount,
                BranchCode = data.BranchCode,
                ChequeNumber = data.ChequeNumber,
                CreditorAmount = data.CreditorAmount,
                DebtorAmount = data.DebtorAmount,
                Description = data.Description,
                DestinationDepositNumber = data.DestDepositNumber,
                DocumentNumber = data.DocNumber,
                FirstNameDestinationAccountHolder = data.FirstNameDestAccountHolder,
                LastNameDestinationAccountHolder = data.LastNameDestAccountHolder,
                SourceDepositNumber = data.SourceDepositNumber,
                TransactionAmount = data.TransactionAmount,
                TransactionCode = data.TransactionCode,
                TransactionDate = data.TransactionDate,
                TransferMoneyBillNumber = data.TransferMoneyBillNumber,
                UniqueId = data.UniqueId
            };
        }
    }
}