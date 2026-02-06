using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
 

namespace Mediator.In.ModernBanking.SendTransferOtp.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ErrorItem> ErrorList { get; set; }

        public static string Set(Message message, string responseModel = null, UnsuccessResponseModel unsuccessResponseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Set(responseModel),
                ErrorList = GenerateErrorListItem(unsuccessResponseModel)
            }.ToJson();
        }

        public static List<ErrorItem> GenerateErrorListItem(UnsuccessResponseModel unsuccessResponseModel)
        {
          
            if (unsuccessResponseModel == null || unsuccessResponseModel.Validations == null || !unsuccessResponseModel.Validations.Any())
            {
                return null;
            }

            var errorItems = new List<ErrorItem>();
            foreach (var validation in unsuccessResponseModel.Validations)
            {
                var paramName = validation.Key.Split('.').Last();
                Dictionary<string, string> mapping = new Dictionary<string, string> {
                    {"TrxType","TransactionType" } ,
                    {"TransferData","TransferData" } ,
                    {"Destination","DestDepositNumber" } ,
                    {"Amount","Amount" } 
                };
                var validationArray = validation.Key.Split('.');
                var paramPath = validationArray.Length == 3 ? validationArray[1] + "." + mapping[paramName] : mapping[paramName];
                var errorItem = new ErrorItem { Desc = validation.Value.First(), Code = 1038, ParamName = mapping[paramName] , ParamPath = paramPath  };
                errorItems.Add(errorItem);
            }
            return errorItems;
            
        }
    }

    public class ResultData
    {
        public string SecondFactor { get; set; }

        public static ResultData Set(string responseModel)
        {
            return responseModel == null ? null : new ResultData
            {
                SecondFactor = responseModel
            };
        }
    }
}
