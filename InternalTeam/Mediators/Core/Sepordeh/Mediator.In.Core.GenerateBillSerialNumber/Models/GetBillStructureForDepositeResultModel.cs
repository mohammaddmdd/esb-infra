namespace Mediator.In.Core.GenerateBillSerialNumber.Models
{
    public class GetBillStructureForDepositeResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public Result ResultData { get; set; }
    }

    public class Result
    {
        public string TransferMoneyBillStructure { get; set; }
    }
}