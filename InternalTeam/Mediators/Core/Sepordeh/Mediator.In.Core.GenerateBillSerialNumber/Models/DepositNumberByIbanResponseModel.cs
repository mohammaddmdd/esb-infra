namespace Mediator.In.Core.GenerateBillSerialNumber.Models
{
    public class DepositNumberByIbanResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public DepositNumberByIbanResultData ResultData { get; set; }
    }

    public class DepositNumberByIbanResultData
    {
        public string DepositNumber { get; set; }
    }
}