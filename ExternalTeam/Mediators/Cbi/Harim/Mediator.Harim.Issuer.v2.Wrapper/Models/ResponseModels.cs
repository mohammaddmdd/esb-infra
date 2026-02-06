using Mediator.Harim.Issuer.v2.Wrapper.Models.SubModels;

namespace Mediator.Harim.Issuer.v2.Wrapper.Models
{
    public class Response
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public ResponseData ResultData { get; set; }
    }   
}
