using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.DepositIbanInfo.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
        
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ErrorItem> ErrorList { get; set; }
        public static string Set(Message message, ResponseModel responseModel = null, ErrorResponseModel errorResponseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = Result.Set(responseModel),
                ErrorList= GenerateErrorListItem(errorResponseModel)
            }.ToJson();
        }

        public static List<ErrorItem> GenerateErrorListItem(ErrorResponseModel errorResponseModel)
        {
            if (errorResponseModel == null)
                return null;

            var errorItems = new List<ErrorItem>();
               
                var errorItem = new ErrorItem { Desc = errorResponseModel.Message, Code = 1038, ParamName = "Iban" };
                errorItems.Add(errorItem);
            
            return errorItems;
        }
    }

    public class Result
    {
        public string RequestedIban { get; set; }
        public string AccountStatus { get; set; }
        public string AccountStatusName { get; set; }
        public string PaymentId { get; set; }
        public string PaymentIdValid { get; set; }
        public List<AccountOwners> AccountOwners { get; set; }
        

        public static Result Set(ResponseModel responseModel)
        {
            return responseModel == null ? null : new Result {
            RequestedIban = responseModel.RequestedIban,
            AccountStatus = responseModel.AccountStatus,
            AccountStatusName = responseModel.AccountStatusName,
            PaymentId = responseModel.PaymentId,
            PaymentIdValid = responseModel.PaymentIdValid,
            AccountOwners = responseModel.AccountOwners?.Select( x=> new AccountOwners
                {
                    FirstName = x.FirstName,    
                    LastName = x.LastName,  
                }).ToList()
            };
        }
    }

    public class AccountOwners
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}

