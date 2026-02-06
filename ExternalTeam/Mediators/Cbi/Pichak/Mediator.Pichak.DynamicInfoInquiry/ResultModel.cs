using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Pichak.DynamicInfoInquiry
{
    public class ResultModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultData ResultData { get; set; }

        internal static ResultModel CreateSuccess(Message message, PichakSuccessResponse successResponse, string requestTraceId)
        {
            if (message == null)
                return null;

            return new ResultModel()
            {
                RsCode = message.RsCode,
                IsSuccess = true,
                Message = message.FaMessage,
                ResultData = ResultData.Set(successResponse, requestTraceId)
            };
        }

        public static ResultModel CreateFailed(Message message, string traceId)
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

        public static ResultModel CreateFailed(Message rootMessage, Message errorMessage, PichakFailedValidationResponseModel failedValidationResponseModel, string traceId)
        {
            if (failedValidationResponseModel == null)
                return null;
            var errorList = failedValidationResponseModel.ErrorMessage?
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
        public List<ChequeHolder> Holders { get; set; }

        internal static ResultData Set(PichakSuccessResponse successResponse, string requestTraceId)
        {
            return new ResultData()
            {
                RequestTraceId = requestTraceId,
                Holders = successResponse.Holders != null && successResponse.Holders.Any() ? successResponse.Holders.Select(ChequeHolder.Set).ToList() : null
            };
        }

        internal static ResultData Set(string requestTraceId)
        {
            return new ResultData()
            {
                RequestTraceId = requestTraceId,
            };
        }
    }

    public class ChequeHolder
    {
        public string Name { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }

        internal static ChequeHolder Set(Holder holder)
        {
            if (holder == null)
                return null;
            return new ChequeHolder()
            {
                Name = holder.Name,
                IdCode = holder.IdCode,
                IdType = holder.IdType
            };
        }
    }
}
