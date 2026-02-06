using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Pichak.InnerBankCashing
{
    public interface IResultModel
    {
        int RsCode { get; set; }
        bool IsSuccess { get; set; }
        string Message { get; set; }
    }

    public class ResultModel : IResultModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultData ResultData { get; set; }

        public static async Task<IResultModel> CreateSuccessAsync(IRequestManager requestManager, Message message, PichakResponse pichakResponse, string traceId)
        {
            if (message == null)
                return null;

            return new ResultModel
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = await ResultData.SetAsync(requestManager, pichakResponse, traceId)
            };
        }

        public static IResultModel CreateFailed(Message message, string traceId)
        {
            if (message == null)
                return null;
            return new ResultModel
            {
                RsCode = message.RsCode,
                IsSuccess = false,
                Message = message.FaMessage,
                ResultData = ResultData.Set(traceId)
            };
        }

        public static IResultModel CreateFailed(Message rootMessage, Message errorMessage, PichackFailedValidationResponseModel failedValidationResponseModel, string traceId)
        {
            if (failedValidationResponseModel == null)
                return null;
            var errorList = failedValidationResponseModel.errorMessage?
                     .Where(x => !x.Key.Trim().Contains(' '))
                     ?.Select(x => new ErrorItem
                     {
                         ParamName = x.Key.Split('.').Last(),
                         Code = errorMessage.RsCode,
                         ParamPath = x.Key,
                         Desc = errorMessage.FaMessage
                     })?.ToList();

            return new ResultModel
            {
                RsCode = rootMessage.RsCode,
                IsSuccess = false,
                Message = rootMessage.FaMessage,
                ResultData = ResultData.Set(traceId),
                ErrorList = errorList != null && errorList.Any() ? errorList : null
            };
        }
    }

    public class ResultData
    {
        public string RequestTraceId { get; set; }
        public bool ResultCashing { get; set; }
        public ConflictResult[] ConflictList { get; set; }

        public static async Task<ResultData> SetAsync(IRequestManager requestManager, PichakResponse pichakResponse, string traceId)
        {
            if (pichakResponse == null)
                return null;

            return new ResultData
            {
                RequestTraceId = traceId,
                ResultCashing = pichakResponse.resultCashing,
                ConflictList = (pichakResponse.conflictList == null || !pichakResponse.conflictList.Any()) ? null : await Task.WhenAll(pichakResponse.conflictList.Select(s => ConflictResult.SetAsync(requestManager, s)).ToList())
            };
        }

        public static ResultData Set(string traceId)
        {
            if (string.IsNullOrWhiteSpace(traceId))
                return null;

            return new ResultData
            {
                RequestTraceId = traceId
            };
        }
    }

    public class ConflictResult
    {
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }

        public static async Task<ConflictResult> SetAsync(IRequestManager requestManager, Conflict conflict)
        {
            if (conflict == null)
                return null;

            var message = await requestManager.GetThirdPartyResultMessages("Pichak", conflict.errorCode);

            return new ConflictResult
            {
                ErrorCode = message.RsCode.ToString(),
                ErrorMessage = message.FaMessage
            };
        }
    }
}
