using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.In.Core.DepositIbanInquiryReceive.End.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static string Set(bool isSuccess, string message, int rsCode, string iban = null, ResultShebaInfo responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = isSuccess ? ResultData.Set(responseModel, iban) : null
            }.ToJson();
        }
    }

    public class ResultData
    {
        public bool? PaymentCodeValid { get; set; }
        public string PaymentCode { get; set; }
        public string AccountStatus { get; set; }
        public string AccountComment { get; set; }
        public string AccountName { get; set; }
        public string ReferenceNumber { get; set; }
        public string DepositNumber { get; set; }
        public string Iban { get; set; }
        public string AccountType { get; set; }
        public List<ShareCustomer> SharedCustomers { get; set; }

        public static ResultData Set(ResultShebaInfo responseModel, string iban)
        {
            return new ResultData
            {
                PaymentCodeValid = responseModel.PaymentCodeValid?.ToSafeBool(),
                PaymentCode = responseModel.PaymentCode,
                AccountStatus = responseModel.AccountStatus,
                AccountComment = responseModel.AccountComment,
                DepositNumber = responseModel.AccountNumber,
                AccountName = responseModel.AccountName,
                ReferenceNumber = responseModel.ReferenceNumber,
                Iban = iban,
                AccountType = responseModel.AccountStatusCode,
                SharedCustomers = responseModel.AccountOwners?.Select(x => new ShareCustomer
                {
                    FirstName = x.FirstName,
                    LastName = x.LastName
                }).ToList()
            };
        }
    }
    public class ShareCustomer
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string CheckActivityStatus { get; set; }
        public string NotRegistered { get; set; }
        public string SpecialReal { get; set; }
        public string IsSpecial { get; set; }
        public string Real { get; set; }
        public string Id { get; set; }
        public bool? LiveStatus { get; set; }
    }
}

