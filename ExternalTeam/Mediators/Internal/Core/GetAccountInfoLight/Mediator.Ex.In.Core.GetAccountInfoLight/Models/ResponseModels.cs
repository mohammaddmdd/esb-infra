using Mediator.Ex.In.Core.GetAccountInfoLight.Models.SubModels;

namespace Mediator.Ex.In.Core.GetAccountInfoLight.Models
{
    public class Response
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public GetAccountInfoLightResultData ResultData { get; set; }
    }
}
