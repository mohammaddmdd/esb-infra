namespace Mediator.In.Fraud.General.Models
{
    public class ResponseModel
    {
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public Error[] Errors { get; set; }
        public object Result { get; set; }
    }

    public class Error
    {
        public string ParamName { get; set; }
        public string ParamPath { get; set; }
        public int Code { get; set; }
        public string Description { get; set; }
    }
}
