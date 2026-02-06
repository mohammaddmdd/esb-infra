namespace Mediator.Pod.ResetPassword
{
    internal class ResponseModel
    {
        public string timeStamp { get; set; }
        public string status { get; set; }
        public string message { get; set; }
        public string data { get; set; }
        public Error error { get; set; }
        public string traceno { get; set; }
    }
    public class Error
    {
        public string errorCode { get; set; }
        public string errorMsg { get; set; }
    }
}