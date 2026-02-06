using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Mediators.Core.PayaSatna.BatchTransferSatna.Models
{
    public class ResultDataModelTest
    {
        public string TransactionCode { get; set; }
        public string TransactionDate { get; set; }
        public List<C2CReturn> Result { get; set; }
    }
    public class C2CReturn
    {
        public string SenderReturnDepositNumber { get; set; }
        public string SenderCustomerNumber { get; set; }
        public string SenderName { get; set; }
        public string SenderLastName { get; set; }
        public string SenderNationalCode { get; set; }
        public string Amount { get; set; }
        public CurrencyModel Currency { get; set; }
        public string RecieverName { get; set; }
        public string RecieverLastName { get; set; }
        public string DestBranchName { get; set; }
        public string RecieverDepositNumber { get; set; }
        public string UserReferenceNumber { get; set; }
        public string CreationTime { get; set; }
        public string CreationDate { get; set; }
        public string StatusCode { get; set; }
        public string StatusValue { get; set; }
        public string TransactionChannelType { get; set; }
        public string Description { get; set; }
        public string SenderDepositNumber { get; set; }
        public string InstructionId { get; set; }
        public string Detail { get; set; }
        public string DetailType { get; set; }
        public string SenderShahabCode { get; set; }
        public string CommissionDepositNumber { get; set; }
        public string CommissionAmount { get; set; }
        public string SenderPostalCode { get; set; }
        public string DestBankName { get; set; }
        public string RegistrantCustomerNumber { get; set; }
        public string FileUniqueIdentifier { get; set; }
        public string AsyncTrackerId { get; set; }
    }

    public class CurrencyModel
    {
        public string CurrencyId { get; set; }
        public string CurrencyName { get; set; }

    }
}
