using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Safteh.FinalizePromissoryWithPayment.Order.Models
{
    public class SatnaOutputRequest
    {
        //public long Amount { get; set; }

        //public string DestionationDepNum { get; set; }

        //public string RecieverName { get; set; }

        //public string RecieverLastname { get; set; }

        //public string SourceDepNum { get; set; }

        //public string Description { get; set; }

        //public string TransactionId { get; set; }

        //public bool IsAutoVerify { get; set; }

        //public string TransactionBillNumber { get; set; }

        //public string DetailType { get; set; }

        //public string TransactionDate { get; set; }

        //public string SenderReturnDepositNumber { get; set; }

        //public string SenderCustomerNumber { get; set; }

        //public string DestBankCode { get; set; }

        //public string CommissionDepositNumber { get; set; }

        //public bool IsFromBox { get; set; }

        //public string SenderShahabCode { get; set; }

        //public string SenderPostalCode { get; set; }

        //public string SenderNationalCode { get; set; }

        //public string SenderNameOrCompanyType { get; set; }

        //public string SenderFamilyNameOrCompanyName { get; set; }

        //public string SentToCentralBankIban { get; set; }

        //public string UserId { get; set; }
        public long Amount { get; set; }

        public string DestionationDepNum { get; set; }

        public string RecieverName { get; set; }

        public string RecieverLastname { get; set; }

        public string TransactionDate { get; set; }

        public string SourceDepNum { get; set; }

        public string Description { get; set; }

        public string TransactionId { get; set; }

        public string DetailType { get; set; }

        public bool IsAutoVerify { get; set; }

        public long TransactionBillNumber { get; set; }

        public long UserId { get; set; }

        public string CommissionDepositNumber { get; set; }

        public string SenderReturnDepositNumber { get; set; }

        public long SenderCustomerNumber { get; set; }

        public string DestBankCode { get; set; }

        public string SentToCentralBankIban { get; set; }

        public string SenderShahabCode { get; set; }

        public long SenderPostalCode { get; set; }

        public string SenderNationalCode { get; set; }

        public string SenderNameOrCompanyType { get; set; }

        public string SenderFamilyNameOrCompanyName { get; set; }

        public bool IsFromBox { get; set; }

        internal static SatnaOutputRequest Set(InputRequest inputRequest, string destionationDepNum, string recieverName, string recieverlastName)
        {
            if (inputRequest == null)
                return null;

            return new SatnaOutputRequest()
            {
                Amount = inputRequest.Amount,
                DestionationDepNum = destionationDepNum,
                RecieverName = recieverName,
                RecieverLastname = recieverlastName,
                SourceDepNum = inputRequest.SourceDepNum,
                Description = inputRequest.Description,
                TransactionId = inputRequest.TransactionId,
                IsAutoVerify = false,
                TransactionBillNumber = inputRequest.RequestId.ToSafeLong(),
                DetailType = inputRequest.DetailType,
                TransactionDate = inputRequest.TransactionDate,
                SenderReturnDepositNumber = inputRequest.SenderReturnDepositNumber,
                SenderCustomerNumber = inputRequest.SenderCustomerNumber.ToSafeLong(),
                DestBankCode = inputRequest.DestBankCode,
                CommissionDepositNumber = inputRequest.CommissionDepositNumber,
                IsFromBox = inputRequest.IsFromBox,
                SenderShahabCode = inputRequest.SenderShahabCode,
                SenderPostalCode = inputRequest.SenderPostalCode.ToSafeLong(),
                SenderNationalCode = inputRequest.SenderNationalCode,
                SenderNameOrCompanyType = inputRequest.SenderNameOrCompanyType,
                SenderFamilyNameOrCompanyName = inputRequest.SenderFamilyNameOrCompanyName,
                SentToCentralBankIban = inputRequest.SentToCentralBankIban,
                UserId = inputRequest.UserId.ToSafeLong()
            };
        }
    }

    public class SsoOutputRequest
    {
        public string DataToBeSigned { get; set; }
        public string DataToBeDisplayed { get; set; }
        public static SsoOutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;
            return new SsoOutputRequest
            {
                DataToBeSigned = inputRequest.SignedPdf,
                DataToBeDisplayed = inputRequest.DataToBeDisplayed
            };
        }
    }
}
