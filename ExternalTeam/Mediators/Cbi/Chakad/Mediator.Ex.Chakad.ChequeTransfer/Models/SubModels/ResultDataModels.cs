using System.ComponentModel;

namespace Mediator.Ex.Chakad.ChequeTransfer.Models.SubModels
{
    public class ResultData
    {
        [Description("کد رهگیری")]
        public string RequestTraceId { get; set; }

        internal static ResultData Create(string requestTraceId)
        {
            return new ResultData { RequestTraceId = requestTraceId };
        }
    }
    internal class SuccessResultData : ResultData
    {
        [Description("نتیجه تراکنش")]
        public int? ResultCode { get; set; }

        internal static SuccessResultData Create(string requestTraceId, Response response)
        {
            if (response == null)
                return null;
            return new SuccessResultData { RequestTraceId = requestTraceId, ResultCode = response.ResultCode };
        }
    }
}
