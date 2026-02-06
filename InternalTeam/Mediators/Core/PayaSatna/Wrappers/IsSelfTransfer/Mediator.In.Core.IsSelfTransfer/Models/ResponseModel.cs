namespace Mediator.In.Core.IsSelfTransfer.Models
{
    public class SearchCustomerByNumberResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultDataModel ResultData { get; set; }
    }

    public class ResultDataModel
    {
        public string CustomerType { get; set; }
        public string NationalCode { get; set; }
        public string UniversalId { get; set; }
    }
}
