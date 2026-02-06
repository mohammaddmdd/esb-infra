namespace Mediator.In.SUPPS.Wrapper.Models
{
    public class ResponseModel<T>
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<string> ErrorList { get; set; }
        public T ResultData { get; set; }
    }
}
