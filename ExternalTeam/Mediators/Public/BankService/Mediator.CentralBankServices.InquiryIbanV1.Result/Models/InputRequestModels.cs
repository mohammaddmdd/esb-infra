using Mediator.CentralBankServices.InquiryIbanV1.Result.Models.SubModels;

namespace Mediator.CentralBankServices.InquiryIbanV1.Result.Models
{
    public class InputRequest
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public ResultData ResultData { get; set; }

    }
    public class PodInputRequest
    {
        public bool IsSuccess { get; set; }
        
        public int RsCode { get; set; }
        
        public PodResultData ResultData { get; set; }
    }
}
