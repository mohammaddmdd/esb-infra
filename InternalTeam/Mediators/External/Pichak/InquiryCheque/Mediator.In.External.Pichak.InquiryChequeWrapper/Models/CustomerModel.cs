
namespace Mediator.In.External.Pichak.InquiryChequeWrapper.Models
{
    public class CustomerModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public ResultData ResultData { get; set; }
    }
    public class ResultData
    {
        public string CustomerType { get; set; }
        public string NationalCode { get; set; }
        public string Shahab { get; set; }
    }
}
