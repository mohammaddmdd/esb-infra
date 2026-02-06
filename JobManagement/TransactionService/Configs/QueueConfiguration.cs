namespace TransactionService
{
    public class QueueConfiguration
    {
        public string ConnectionUri { get; set; }
        public string QueueName { get; set; }
        public string ReverseJobStartTime { get; set; }
        private int _reverseJobInterval;
        public int ReverseJobInterval {
            get => _reverseJobInterval * 1000;
            set => _reverseJobInterval = value;
        }
    }
}
