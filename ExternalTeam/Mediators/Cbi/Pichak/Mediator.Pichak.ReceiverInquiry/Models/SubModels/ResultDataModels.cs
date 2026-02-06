using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace Mediator.Pichak.ReceiverInquiry.Models.SubModels
{
    public class ResultData
    {
        public string RequestTraceId { get; set; }
        public IResultReceiver[] ReceiversList { get; set; }
        public static async Task<ResultData> SetAsync(IRequestManager requestManager, Response pichakResponse, string traceId)
        {
            return new ResultData
            {
                RequestTraceId = traceId,
                ReceiversList = await Task.WhenAll((pichakResponse.ReceiversList ?? new List<PichakResponseReceiver>()).Select(s => ResultReceiver.Create(requestManager, s)).ToList())
            };
        }
        public static async Task<ResultData> SetWithInquiryResultCode(IRequestManager requestManager, Response pichakResponse, string traceId)
        {
            return new ResultData
            {
                RequestTraceId = traceId,
                ReceiversList = await Task.WhenAll((pichakResponse.ReceiversList ?? new List<PichakResponseReceiver>()).Select(s => ResultReceiverWithInquiryResultCode.Create(requestManager, s)).ToList())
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
}
