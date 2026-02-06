using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Shared;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public ResultData ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        internal static Result CreateSuccess(Message message, ResponseData data)
        {
            if (message == null) return null;
            return new Result
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = new ResultData
                {
                    ChequeInquiryStatus = data.ChequeInquiryStatus,
                    ChequeSerial = data.ChequeSerial,
                    TrackId = data.TrackId
                }
            };
        }

        internal static Result CreateFailed(Message message, List<ErrorItem> errors)
        {
            if (message == null) return null;
            return new Result
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ErrorList = errors
            };
        }
    }
    public class ResultData
    {
        public string TrackId { get; set; }
        public string ChequeSerial { get; set; }
        public ChequeInquiryStatus ChequeInquiryStatus { get; set; }
    }

    public class ChequeInquiryStatus
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IBAN { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BankCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BankName { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BranchCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<PersonInquiryStatus> AccountOwnerInquiryStatus { get; set; }

        public string ErrorCode { get; set; }
        public string ErrorDescription { get; set; }

        public static ChequeInquiryStatus CreateSuccess()
        {
            return new ChequeInquiryStatus
            {
                BankCode = RandomGenerator.StringMaker.Get(),
                BankName = RandomGenerator.StringMaker.Get(),
                BranchCode = RandomGenerator.StringMaker.Get(),
                IBAN = RandomGenerator.StringMaker.Get(),
                ErrorCode = Const.SayadTestSuccessedCode,
                ErrorDescription = RandomGenerator.StringMaker.Get(),
                AccountOwnerInquiryStatus = PersonInquiryStatus.Create()
            };
        }
        public static ChequeInquiryStatus CreateFailed()
        {
            return new ChequeInquiryStatus
            {
                ErrorCode = Const.SayadTestFailedCode,
                ErrorDescription = RandomGenerator.StringMaker.Get(),
            };
        }
    }

    public class PersonInquiryStatus
    {
        public string Name { get; set; }
        public string LastUpdate { get; set; }
        public string Status { get; set; }

        public static List<PersonInquiryStatus> Create()
        {
            var list = new List<PersonInquiryStatus>();
            for (int i = 0; i < 2; i++)
            {
                list.Add(new PersonInquiryStatus
                {
                    LastUpdate = RandomGenerator.StringMaker.Get(),
                    Name = RandomGenerator.StringMaker.Get(),
                    Status = RandomGenerator.StringMaker.Get()
                });
            }
            return list;
        }

    }
}
