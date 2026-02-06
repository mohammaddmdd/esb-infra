using Mediator.Proxy.SabteAhval.GetPersonImageWithoutNationalCard.Models.SubModels;

namespace Mediator.Proxy.SabteAhval.GetPersonImageWithoutNationalCard.Models
{
    public class Response
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }
        
        public ResultData ResultData { get; set; }
    }
}
