namespace Mediator.In.Edgham.Kowsar.InstallmentPayment.Models
{
    public class NotificationRequestModel
    {
        public string Id { get; set; }
        public int NotifKind { get; set; }
        public int RetryCount { get; set; }
        public int DataKind { get; set; }
        public string Body { get; set; }
    }
}
