using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ESBResultData = Mediator.Pichak.ReceiverInquiry.Models.SubModels.ResultData;

namespace Mediator.Pichak.ReceiverInquiry.Models
{
    public interface IResult
    {
        int RsCode { get; set; }
        bool IsSuccess { get; set; }
        string Message { get; set; }
    }

    public class Result : IResult
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ESBResultData ResultData { get; set; }

        public static async Task<IResult> CreateSuccess(IRequestManager requestManager, Message message, Response response, string traceId)
        {
            if (message == null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = true,
                Message = message.FaMessage,
                ResultData = await ESBResultData.SetAsync(requestManager, response, traceId)
            };
        }
        public static async Task<IResult> CreateSuccessWithInquiryResultCode(IRequestManager requestManager, Message message, Response response, string traceId)
        {
            if (message == null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = true,
                Message = message.FaMessage,
                ResultData = await ESBResultData.SetWithInquiryResultCode(requestManager, response, traceId)
            };
        }

        public static IResult CreateFailed(Message message, string traceId, List<ErrorItem> errorItems = null)
        {
            if (message == null)
                return null;
            return new Result
                     {
                RsCode = message.RsCode,
                IsSuccess = false,
                Message = message.FaMessage,
                ResultData = ESBResultData.Set(traceId),
                ErrorList = errorItems != null && errorItems.Any() ? errorItems : null
            };
        }
    }

    public class ResultReceiver
    {
        public string ReceiverName { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }
        public string InquiryResult { get; set; }
        public string InquiryResultCode { get; set; }

        public static async Task<ResultReceiver> SetAsync(IRequestManager requestManager, PichakResponseReceiver receiver)
        {
            if (receiver == null)
                return null;
            var msg = await requestManager.GetThirdPartyResultMessages("Pichak", receiver.InquiryResult);
            return new ResultReceiver
            {
                ReceiverName = receiver.ReceiverName,
                IdCode = receiver.IdCode,
                IdType = receiver.IdType,
                InquiryResult = msg.FaMessage,
                InquiryResultCode = msg.RsCode != 1 ? msg.RsCode.ToString() : null
            };
        }
    }
}
