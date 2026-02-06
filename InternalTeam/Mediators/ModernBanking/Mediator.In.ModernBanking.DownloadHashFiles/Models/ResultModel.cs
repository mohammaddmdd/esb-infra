using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.DownloadHashFiles.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultDataModel ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static string Create(Message message, ResponseModel responseModel = null, ErrorResponseModel errorResponseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = !string.IsNullOrEmpty(errorResponseModel?.Detail) ? errorResponseModel?.Detail : message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Create(responseModel)
            }.ToJson();
        }
    }
    public class ErrorResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static string CreateErrorResultModel(Message message, ResponseModel responseModel = null, ErrorResponseModel errorResponseModel = null)
        {
            return new ErrorResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = !string.IsNullOrEmpty(errorResponseModel?.Detail) ? errorResponseModel?.Detail : message.FaMessage,
                RsCode = message.RsCode,
                ResultData = errorResponseModel.Errors != null && !errorResponseModel.Errors.Any() ? null : ResultDataModel.Create(responseModel),
                ErrorList = GenerateErrorListItem(errorResponseModel)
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