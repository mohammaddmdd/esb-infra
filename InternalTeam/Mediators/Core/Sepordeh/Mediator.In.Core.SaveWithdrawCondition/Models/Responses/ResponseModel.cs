namespace Mediator.In.Core.SaveWithdrawCondition.Models.Responses
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public object ErrorList { get; set; }
        public string Message { get; set; }
        public string RsCode { get; set; }
    }
}
