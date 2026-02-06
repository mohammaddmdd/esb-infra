using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Linq;

namespace Mediator.In.ModernBanking.DisableMandate.Models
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
        public static string Set(bool isSuccess, string message, int rsCode, ResponseModel responseModel = null, ErrorResponseModel errorResponseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(responseModel),
                ErrorList = Result.GenerateErrorListItem(errorResponseModel)
            }.ToJson();
        }
    }

    public class Result
    {
        public string UniqueNumber { get; set; }
        public string NewRecordVersion { get; set; }

        public static Result Set(ResponseModel responseModel)
        {
            return responseModel == null ? null : new Result
            {
                NewRecordVersion = responseModel?.NewRecordVersion,
                UniqueNumber = responseModel?.UniqueNumber
            };
        }

        public static List<ErrorItem> GenerateErrorListItem(ErrorResponseModel errorResponseModel)
        {
            if (errorResponseModel == null || errorResponseModel?.Errors == null)
                return null;

            var errorListItem = new List<ErrorItem>();

            if (errorResponseModel.Errors.UniqueNumber != null && errorResponseModel.Errors.UniqueNumber.Any())
                foreach (var errorItem in errorResponseModel.Errors.UniqueNumber)
                    errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamName = "UniqueNumber", ParamPath = "UniqueNumber" });

            if (errorResponseModel.Errors.RecordVersion != null && errorResponseModel.Errors.RecordVersion.Any())
                foreach (var errorItem in errorResponseModel.Errors.RecordVersion)
                    errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamName = "RecordVersion", ParamPath = "RecordVersion" });

            return errorListItem;
        }
    }
}


