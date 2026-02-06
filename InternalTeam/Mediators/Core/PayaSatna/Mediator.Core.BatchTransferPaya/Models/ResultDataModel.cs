using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Core.BatchTransferPaya.Models
{
    public class ResultDataModel
    {
        public string TransactionCode { get; set; }
        public string TransactionDate { get; set; }
        public List<Result> Result { get; set; }
        public static ResultDataModel Create(ACHCreditTransferRegistrationVO response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                TransactionCode = response.TransactionCode,
                TransactionDate = response.RequestDateTime,
                Result = response.Cts?.CTRequestReturnResult?.Select(x => new Result
                {
                    Id = x.Id,
                    CommissionDepositNumber = x.CommissionDepositNumber,
                    TransferMoneyBillNumber = x.TransferMoneyBillNumber,
                    EndToEndId = x.EndToEndId,
                    RegisterDate = x.RegisterDate,
                    Address = x.Address,
                    CustomerNumber = x.CustomerNumber,
                    DestinationIban = x.DestinationIBAN,
                    TransferDescription = x.TransferDescription,
                    NationalCode = x.NationalCode,
                    RegistrantBranchCode = x.RegistrantBranchCode,
                    DueDate = x.DueDate,
                    Amount = x.Amount,
                    SourceDepositNumber = x.SourceDepositNumber,
                    SenderReturnDepositNumber = x.SenderReturnDepositNumber,
                    RegisterTime = x.RegisterTime,
                    ReceiverFullName = x.ReceiverFullName,
                    FullName = x.FullName,
                    PhoneNumber = x.PhoneNumber,
                    DepositIban = x.DepositIBAN,
                    DestinationBankCode = x.DestinationBankCode,
                    DestinationBankName = x.DestinationBankName,
                    State = x.State,
                    PostalCode = x.PostalCode
                }).ToList()
            };
        }
    }
    public class Result
    {
        public long Id { get; set; }
        public string TransferMoneyBillNumber { get; set; }
        public string RequestId { get; set; }
        public string CommissionDepositNumber { get; set; }
        public string ShahabCode { get; set; }
        public string DetailType { get; set; }
        public string MobileNumber { get; set; }
        public string ManualId { get; set; }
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
