namespace Mediator.In.CI.IntlAccMoneyGroupXferReq.End.Models
{
    internal class BaseResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
    }
}
