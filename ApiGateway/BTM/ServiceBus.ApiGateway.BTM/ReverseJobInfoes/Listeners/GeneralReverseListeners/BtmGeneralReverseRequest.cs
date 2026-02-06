namespace ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Listeners.GeneralReverseListeners
{
    public class BtmGeneralReverseRequest
    {
        public string TransactionId { get; set; }
        public string RequestId { get; set; }
        public string Token { get; set; } = null;
        public bool ForceReverse { get; set; }
        public bool BtsCall { get; set; } 

    }
}