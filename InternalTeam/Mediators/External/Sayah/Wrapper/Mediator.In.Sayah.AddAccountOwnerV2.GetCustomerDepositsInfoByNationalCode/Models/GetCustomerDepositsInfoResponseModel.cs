namespace Mediator.In.Sayah.AddAccountOwnerV2.GetCustomerDepositsInfoByNationalCode.Models
{
    public class GetCustomerDepositsInfoResponseModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public GetCustomerDepositsInfoResultDataModel ResultData { get; set; }
    }
}
