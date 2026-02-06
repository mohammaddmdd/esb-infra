using System.ComponentModel;
using System.Linq;
using Mediator.Ex.Chakad.InquiryBranchFile.Models.Responses;

namespace Mediator.Ex.Chakad.InquiryBranchFile.Models.Results
{
    class SuccessResultData : ResultData
    {
        [Description("فایل چک")]
        public object ChequeFile { get; set; }
        internal static ResultData Create(string traceId, Response response)
        {
            if (response == null) return null;
            //TODO : check response type in file format
            return new SuccessResultData
            {
                ChequeFile = response.ExtentionData.First().Value,
                RequestTraceId = traceId
            };
        }
    }
}
