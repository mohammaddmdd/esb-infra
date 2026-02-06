using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Cms.ExtendCardExpireDate.Models
{
    interface IResponseBody { }
    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static ResultModel Set(Message message, ExtendCardExpireDateResponseVO responseVO = null)
        {
            return new ResultModel()
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Set(responseVO)
            };
        }
    }


    public class ResultData
    {
        public string Pan { get; set; }
        public string Pan__Part1 { get; set; }
        public string Pan__Part2 { get; set; }
        public string Pan__Part3 { get; set; }
        public string Pan__Part4 { get; set; }
        public string Cvv2 { get; set; }
        public string Track1 { get; set; }
        public string Track2 { get; set; }
        public string Track3 { get; set; }
        public string PersianName { get; set; }
        public string EnglishName { get; set; }
        public string IssueDate { get; set; }
        public string ExpireDate { get; set; }
        public string Cifno { get; set; }
        public string NationalId { get; set; }
        public string Crn { get; set; }
        public string Crmno { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string AccountType { get; set; }
        public string Track1AdditionalField { get; set; }
        public string Track3AdditionalField { get; set; }
        public string Address { get; set; }
        public string Pin1 { get; set; }
        public string Pin2 { get; set; }
        public string Pin1_Part2 { get; set; }
        public string Pin2_Part2 { get; set; }
        public string CardGroupName { get; set; }
        public string CardState { get; set; }
        public string BonCardText { get; set; }
        public string EnforcingBranchCode { get; set; }
        public string MaknaCode { get; set; }
        public string ExtensionType { get; set; }
        public bool PinBlockChanged { get; set; }
        public bool Pin2BlockChanged { get; set; }
        public List<DocNumber> DocNumbers { get; set; }
        public string PostalCode { get; set; }
        public string MobileNumber { get; set; }
        public string ConfirmationCode { get; set; }

        public static ResultData Set(ExtendCardExpireDateResponseVO responseVO = null)
        {
            if (responseVO == null)
            {
                return null;
            }

            return new ResultData()
            {
                AccountType = responseVO.AccountType,
                Address = responseVO.Address,
                BonCardText = responseVO.BonCardText,
                BranchCode = responseVO.BranchCode,
                BranchName = responseVO.BranchName,
                CardGroupName = responseVO.CardGroupName,
                CardState = responseVO.CardState,
                Cifno = responseVO.Cifno,
                ConfirmationCode = responseVO.ConfirmationCode,
                Crmno = responseVO.Crmno,
                Crn = responseVO.Crn,
                Cvv2 = responseVO.Cvv2,
                DocNumbers = responseVO.DocNumbers.Select(x => new DocNumber() { TransactionCode = x.String }).ToList(),
                PostalCode = responseVO.PostalCode,
                MobileNumber = responseVO.MobileNumber,
                EnforcingBranchCode = responseVO.EnforcingBranchId,
                EnglishName = responseVO.EnglishName,
                ExpireDate = responseVO.ExpireDate,
                ExtensionType = responseVO.ExtensionType,
                IssueDate = responseVO.IssueDate,
                MaknaCode = responseVO.MaknaCode,
                NationalId = responseVO.NationalId,
                Pan = responseVO.Pan,
                Pan__Part1 = responseVO.Pan__Part1,
                Pan__Part2 = responseVO.Pan__Part2,
                Pan__Part3 = responseVO.Pan__Part3,
                Pan__Part4 = responseVO.Pan__Part4,
                PersianName = responseVO.PersianName,
                Pin1 = responseVO.Pin1,
                Pin1_Part2 = responseVO.Pin1_Part2,
                Pin2 = responseVO.Pin2,
                Pin2BlockChanged = responseVO.Pin2BlockChanged,
                Pin2_Part2 = responseVO.Pin2_Part2,
                PinBlockChanged = responseVO.PinBlockChanged,
                Track1 = responseVO.Track1,
                Track1AdditionalField = responseVO.Track1AdditionalField,
                Track2 = responseVO.Track2,
                Track3 = responseVO.Track3,
                Track3AdditionalField = responseVO.Track3AdditionalField,
            };
        }
    }

    public class DocNumber
    {
        public string TransactionCode { get; set; }

    }
}
