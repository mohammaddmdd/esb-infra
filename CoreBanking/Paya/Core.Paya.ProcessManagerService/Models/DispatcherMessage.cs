namespace Core.Paya.ProcessManagerService.Models
{
    public class DispatcherMessage
    {
        public int ProcessType { get; set; } // QueueProcess or ...
        public int RequestType { get; set; } //issueDoc or Pod or ...
        public string Body { get; set; }
    }
}
