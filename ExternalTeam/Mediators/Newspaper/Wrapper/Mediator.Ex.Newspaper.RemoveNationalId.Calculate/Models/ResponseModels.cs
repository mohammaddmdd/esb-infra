using Newtonsoft.Json;

namespace Mediator.Ex.Newspaper.RemoveNationalId.Calculate.Models
{
    public class Response
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public object ResultData { get; set; }
        
    }
}
