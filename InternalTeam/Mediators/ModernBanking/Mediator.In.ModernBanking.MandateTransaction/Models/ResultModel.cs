using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.MandateTransaction.Models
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
        public string TransactionStatus { get; set; }
        public string TransactionDate { get; set; }

        public static Result Set(ResponseModel responseModel)
        {
            return responseModel == null ? null : new Result
            {
                UniqueNumber = responseModel?.UniqueNumber,
                TransactionStatus = responseModel?.TransactionStatus,
                TransactionDate = responseModel?.TransactionDate
            };
        }

        public static List<ErrorItem> GenerateErrorListItem(ErrorResponseModel errorResponseModel)
        {
            if (errorResponseModel == null || errorResponseModel?.Errors == null)
                return null;

            var errorListItem = new List<ErrorItem>();

            if (errorResponseModel.Errors.MandateUniqueNumber != null && errorResponseModel.Errors.MandateUniqueNumber.Any())
                foreach (var errorItem in errorResponseModel.Errors.MandateUniqueNumber)
                    errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamName = "MandateUniqueNumber", ParamPath = "MandateUniqueNumber" });

            if (errorResponseModel.Errors.BillId != null && errorResponseModel.Errors.BillId.Any())
                foreach (var errorItem in errorResponseModel.Errors.BillId)
                    errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamName = "BillId", ParamPath = "BillId" });

            if (errorResponseModel.Errors.DepositNumber != null && errorResponseModel.Errors.DepositNumber.Any())
                foreach (var errorItem in errorResponseModel.Errors.DepositNumber)
                    errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamName = "DepositNumber", ParamPath = "DepositNumber" });

            if (errorResponseModel.Errors.Amount != null && errorResponseModel.Errors.Amount.Any())
                foreach (var errorItem in errorResponseModel.Errors.Amount)
                    errorListItem.Add(new ErrorItem { Code = 0, Desc = errorItem, ParamName = "Amount", ParamPath = "Amount" });

            return errorListItem;
        }
    }
}