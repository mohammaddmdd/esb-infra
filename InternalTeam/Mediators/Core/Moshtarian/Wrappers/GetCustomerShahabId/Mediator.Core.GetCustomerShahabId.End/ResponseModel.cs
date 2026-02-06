namespace Mediator.Core.GetCustomerShahabId.End
{
    public class ResponseModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public Resultdata ResultData { get; set; }
    }

    public class Resultdata
    {
        public string NationalCode { get; set; }
        public string Shahab { get; set; }
    }
}
