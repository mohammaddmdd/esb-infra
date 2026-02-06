using System.Collections.Generic;

namespace Test.Unit.Mediators.Core.PayaSatna.BatchTransferPaya.Models
{
    public class ResultModelTest
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultDataModel ResultData { get; set; }
    }
    public class ResultDataModel
    {
        public string TransactionCode { get; set; }
        public string TransactionDate { get; set; }
        public List<Result> Result { get; set; }
    }
    public class Result
    {
        public long Id { get; set; }
        public string TransferMoneyBillNumber { get; set; }
        public string CommissionDepositNumber { get; set; }
        public string EndToEndId { get; set; }
        public string RegisterDate { get; set; }
        public string Address { get; set; }
        public string CustomerNumber { get; set; }
        public string DestinationIban { get; set; }
        public string TransferDescription { get; set; }
        public string NationalCode { get; set; }
        public string RegistrantBranchCode { get; set; }
        public string DueDate { get; set; }
        public decimal Amount { get; set; }
        public string SourceDepositNumber { get; set; }
        public string SenderReturnDepositNumber { get; set; }
        public string RegisterTime { get; set; }
        public string ReceiverFullName { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string DepositIban { get; set; }
        public string DestinationBankCode { get; set; }
        public string DestinationBankName { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
    }
}
