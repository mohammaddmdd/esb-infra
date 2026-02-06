using Mediator.Ex.In.InquiryIbanReceiveCbi.Models.SubModels;

namespace Mediator.Ex.In.InquiryIbanReceiveCbi.Models
{
    public class Response
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }
        public ResponseData ResultData { get; set; }
    }
}
