namespace Mediator.In.Sayah.AddAccountOwnerV2.CheckIsInBlacklistByCustomerNumber.Models
{
    public class CheckIsInBlacklistResponseModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public CheckIsInBlacklistResultDataModel ResultData { get; set; }
    }
}
