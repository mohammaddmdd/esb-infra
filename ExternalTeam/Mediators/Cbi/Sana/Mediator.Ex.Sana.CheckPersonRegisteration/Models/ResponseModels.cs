namespace Mediator.Ex.Sana.CheckPersonRegisteration.Models
{
    public class Response
    {
        public bool? ResultValue { get; set; }
        public string ErrorMessage { get; set; }
        public string ErrorCode { get; set; }

        public string ExceptionString { get; set; }
        public object ExeptionResultType { get; set; }
        public string ExceptionMessage { get; set; }

    }
}
