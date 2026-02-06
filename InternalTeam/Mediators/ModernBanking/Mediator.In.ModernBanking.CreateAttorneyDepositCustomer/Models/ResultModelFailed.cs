using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.CreateAttorneyDepositCustomer.Models
{
    public class ResultModelFailed : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static string Create(Message message, ResponseModel responseModel = null, ErrorResponseModel errorResponseModel = null)
        {
            return new ResultModelFailed
            {
                IsSuccess = message.RsCode == 1,
                Message = !string.IsNullOrEmpty(errorResponseModel?.Title) ? errorResponseModel.Title : message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errorResponseModel == null ? null : GenerateErrorListItem(errorResponseModel)
            }.ToJson();
        }

        public static List<ErrorItem> GenerateErrorListItem(ErrorResponseModel errorModel)
        {
            if (errorModel == null || errorModel.Errors == null)
            {
                return null;
            }

            var errorItems = new List<ErrorItem>();
            foreach (var validation in errorModel.Errors)
            {
                foreach (var item in validation.Value)
                {
                    errorItems.Add(new ErrorItem { Code = 0, Desc = item, ParamPath = validation.Key, ParamName = validation.Key });
                }
            }
            return errorItems;
        }
    }
}
