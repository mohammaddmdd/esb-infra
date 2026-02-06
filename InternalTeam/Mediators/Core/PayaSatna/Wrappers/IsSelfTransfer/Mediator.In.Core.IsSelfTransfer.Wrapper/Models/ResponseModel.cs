namespace Mediator.In.Core.IsSelfTransfer.Wrapper.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public CustomerHasShebaIdResultDataModel ResultData { get; set; }
    }

    public class CustomerHasShebaIdResultDataModel
    {
        public bool IsMatch { get; set; }
    }
}
