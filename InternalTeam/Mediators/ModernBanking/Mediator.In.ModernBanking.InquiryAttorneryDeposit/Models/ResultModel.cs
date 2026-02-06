using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.InquiryAttorneryDeposit.Models
{
    public class ResultModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static string Create(Message message, SuccessResponseModel responseModel = null, UnsuccessResponseModel unsuccessResponse = null)
        {
            return new ResultModel()
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataModel.Create(responseModel),
                ErrorList = GenerateErrorListItem(unsuccessResponse)
            }.ToJson();
        }

        private static List<ErrorItem> GenerateErrorListItem(UnsuccessResponseModel unsuccessResponseModel)
        {

            if (unsuccessResponseModel == null || unsuccessResponseModel.Errors == null || unsuccessResponseModel.Errors.Count == 0)
                return null;

            var errorItems = new List<ErrorItem>();
            foreach (var error in unsuccessResponseModel.Errors)
            {
                var errorItem = new ErrorItem { Desc = error.Value.FirstOrDefault(), Code = 1038, ParamName = error.Key, ParamPath = error.Key };
                errorItems.Add(errorItem);
            }
            return errorItems;

        }
    }
}
