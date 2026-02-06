namespace Mediator.BrGateWS.TransMgrWS.Reverse
{
    public class EndPointResponseType
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string RefNumber { get; set; }
        public string SeqNumber { get; set; }
        public string TransDate { get; set; }
    }
}
