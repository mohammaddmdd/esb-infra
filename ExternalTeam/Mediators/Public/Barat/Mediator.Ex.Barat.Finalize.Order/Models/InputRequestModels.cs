using Mediator.Ex.Barat.Finalize.Order.Models.SubModels;

namespace Mediator.Ex.Barat.Finalize.Order.Models
{
    public class InputRequest
    {
        public string RequestId { get; set; }

        public string ClientInfo { get; set; }
    }
    public class SsoInputRequest
    {
        public bool IsSuccess { get; set; }

        public SsoResultData ResultData { get; set; }
    }
}
