using Mediator.Ex.Samat.GetTraceCD.Result.Models.SubModels;

namespace Mediator.Ex.Samat.GetTraceCD.Result.Models
{
    public class InputRequest 
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string ResultData { get; set; }
        public ThirdPartyResult EndPointResponse { get; set; }
    }
    public class PureInputRequest: ThirdPartyResult
    {
    }
}
