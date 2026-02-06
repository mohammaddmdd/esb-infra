using Mediator.IpgApi.GeneralReverse.Bill.Result.Models.SubModels;

namespace Mediator.IpgApi.GeneralReverse.Bill.Result.Models
{
    public class InputRequest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public InputResultData ResultData { get; set; }       
    }
}
