using Mediator.Ex.Chakad.ChequeIssue.Models.InputRequestModels;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Mediator.Ex.Chakad.ChequeIssue.Models
{
    [Serializable]
    public class ChakadChequeIssueTransaction : TransactionObject
    {
        [Description("شناسه صیاد چک مورد نظر")]
        public string SayadId { get; set; }

        [Description("شماره سریال چک")]
        public string SerialNo { get; set; }

        [Description("شماره سری چک")]
        public string SeriesNo { get; set; }

        [Description("کد شبا حساب عهده")]
        public string FromIban { get; set; }

        [Description("مبلغ چک")]
        public long? Amount { get; set; }

        [Description("تاریخ خورشیدی سررسید چک")]
        public string DueDate { get; set; }

        [Description("شرح چک")]
        public string Description { get; set; }

        [Description("شماره شبا حساب مقصد")]
        public string ToIban { get; set; }

        [Description("کد شعبه عهده چک")]
        public string BranchCode { get; set; }

        [Description("نوع چک")]
        public int? ChequeType { get; set; }

        [Description("رسانه چک")]
        public int? ChequeMedia { get; set; }

        [Description("نوع ارز")]
        public int? Currency { get; set; }

        [Description("بابت")]
        public string Reason { get; set; }

        public List<ChakadCustomerDetail> ChakadCustomerDetails { get; set; }

        public string ErrorCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public static ChakadChequeIssueTransaction Set(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            var chakad = new ChakadChequeIssueTransaction
            {
                SayadId = inputRequest.Cheque.SayadId,
                SerialNo = inputRequest.Cheque.SerialNo,
                FromIban = inputRequest.Cheque.FromIban,
                Amount = inputRequest.Cheque.Amount,
                DueDate = inputRequest.Cheque.DueDate,
                Description = inputRequest.Cheque.Description,
                ToIban = inputRequest.Cheque.ToIban,
                BranchCode = inputRequest.Cheque.BranchCode,
                ChequeType = inputRequest.Cheque.ChequeType,
                ChequeMedia = inputRequest.Cheque.ChequeMedia,
                Currency = inputRequest.Cheque.Currency,
                Reason = inputRequest.Cheque.Reason,
                ChakadCustomerDetails = new List<ChakadCustomerDetail>()
            };

            if (inputRequest.Cheque.AccountOwners != null)
                chakad.ChakadCustomerDetails.AddRange(inputRequest.Cheque.AccountOwners.Select(s => ChakadCustomerDetail.Set(s, "AccountOwner", "ChequeIssue")).ToList());

            if (inputRequest.Cheque.Receivers != null)
                chakad.ChakadCustomerDetails.AddRange(inputRequest.Cheque.Receivers.Select(s => ChakadCustomerDetail.Set(s, "Receiver", "ChequeIssue")).ToList());

            var signers = inputRequest.Cheque.Signers;
            if (signers != null)
            {
                chakad.ChakadCustomerDetails.AddRange(signers.Select(s => ChakadCustomerDetail.Set(s.Signer, "Signer", "ChequeIssue", s.LegalStamp)).ToList());

                chakad.ChakadCustomerDetails.AddRange(signers.Where(x => x.SignGrantor != null).Select(s => ChakadCustomerDetail.Set(s.SignGrantor, "SignGrantor", "ChequeIssue", s.LegalStamp)).ToList());
            }

            if (inputRequest.Cheque.Guarantors != null)
                chakad.ChakadCustomerDetails.AddRange(inputRequest.Cheque.Guarantors.Select(s => ChakadCustomerDetail.Set(s, "Guarantor", "ChequeIssue")).ToList());

            return chakad;
        }
    }

    [Serializable]
    public class ChakadCustomerDetail : ICustomer
    {
        public string CustomerType { get; set; }

        public string ShahabId { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string Name { get; set; }

        public string ServiceName { get; set; }

        public int? LegalStamp { get; set; }

        public static ChakadCustomerDetail Set(ICustomer customer, string customerType, string seriveName, int? legalStamp = null)
        {
            if (customer == null) return null;

            return new ChakadCustomerDetail
            {
                CustomerType = customerType,
                ShahabId = customer.ShahabId,
                IdCode = customer.IdCode,
                IdType = customer.IdType,
                ServiceName = seriveName,
                LegalStamp = legalStamp
            };
        }
    }
}
