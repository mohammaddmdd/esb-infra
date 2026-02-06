namespace Mediator.Pichak.TransferCheque.SendSMS.Order.Models
{
    public class InputRequest
    {
        public Holder Holder { get; set; }
        public string SayadId { get; set; }
    }

    public class Holder
    {
        public string IdCode { get; set; }
    }

    public class ResultInputRequest
    {
        public bool IsSuccess { get; set; }
    }
}
