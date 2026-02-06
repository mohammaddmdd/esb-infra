namespace IBMProxy.Queues.CBModels
{
    public class Header
    {
        public string Sender { get; set; }
        public string Receiver { get; set; }
        public string Mode { get; set; }
        public string Timestamp { get; set; }
        public string SeqNum { get; set; }
    }

    public class MQMsg
    {
        public string Body { get; set; }
        public Header Header { get; set; }

    }
}
