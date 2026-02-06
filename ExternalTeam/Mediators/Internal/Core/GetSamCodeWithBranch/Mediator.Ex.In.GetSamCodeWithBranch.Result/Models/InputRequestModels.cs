namespace Mediator.Ex.In.GetSamCodeWithBranch.Result.Models
{    
    public class InputRequest 
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public ResultData ResultData { get; set; }
    }

    public class ResultData
    {
        public string BranchCode { get; set; }
        public string SamCode { get; set; }
    }
}
