using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace Mediator.In.Core.DepositIbanInquiryReceive.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static string Set(Message message, string iban = null, ResponseModel responseModel = null, Message04ServiceReturnVO message04ServiceReturnVO = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Set(responseModel, message04ServiceReturnVO, iban)
            }.ToJson();
        }
    }

    public class ResultData
    {
        public bool? PaymentCodeValid { get; set; }
        public string PaymentCode { get; set; }
        public string AccountStatus { get; set; }
        public string AccountComment { get; set; }
        public string DepositNumber { get; set; }
        public string Iban { get; set; }
        public string AccountType { get; set; }
        public List<ShareCustomer> SharedCustomers { get; set; }

        public static ResultData Set(ResponseModel responseModel, Message04ServiceReturnVO message04ServiceReturnVO, string iban)
        {
            if (responseModel != null)
                return new ResultData
                {
                    PaymentCodeValid = responseModel?.PaymentCodeValid,
                    PaymentCode = responseModel?.PaymentCode,
                    AccountStatus = responseModel?.AccountStatus,
                    AccountComment = responseModel?.DepositTitle,
                    DepositNumber = responseModel?.DepositNumber,
                    Iban = iban,
                    AccountType = responseModel?.AccountType,
                    SharedCustomers = ShareCustomer.Set(responseModel?.SharedCustomers?.SharedCustomer)
                };
            else if (message04ServiceReturnVO != null)
                return new ResultData
                {
                    PaymentCodeValid = message04ServiceReturnVO?.PaymentCodeValid.ToSafeBool(),
                    PaymentCode = message04ServiceReturnVO?.PaymentCode,
                    AccountStatus = message04ServiceReturnVO?.AccountStatus,
                    Iban = iban
                };
            else return null;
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
        public string IsInitializeSignatures { get; set; }
        public string IsendSettleManager { get; set; }
        public string Title { get; set; }


        public static List<ShareCustomer> Set(List<SharedCustomer> sharedCustomer)
        {
            return sharedCustomer?.Select(x => new ShareCustomer
            {
                FirstName = x?.FirstName,
                LastName = x?.LastName,
                CheckActivityStatus = x?.CheckActivityStatus,
                NotRegistered = x?.NotRegistered,
                SpecialReal = x?.SpecialReal,
                IsSpecial = x?.IsSpecial,
                Real = x?.Real,
                Id = x?.Id,
                LiveStatus = x?.LiveStatus,
                Title = x?.Title,
                IsendSettleManager = x?.IsendSettleManager,
                IsInitializeSignatures = x?.IsInitializeSignatures
            }).ToList();
        }
    }
}
