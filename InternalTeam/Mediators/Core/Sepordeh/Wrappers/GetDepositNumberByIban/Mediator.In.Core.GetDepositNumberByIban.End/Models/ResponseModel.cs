namespace Mediator.In.Core.GetDepositNumberByIban.End.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultData ResultData { get; set; }
    }

    public class ResultData
    {
        public PodAccount PodAccount { get; set; }
    }

    public class PodAccount
    {
        public string DepositNumber { get; set; }
    }
}
