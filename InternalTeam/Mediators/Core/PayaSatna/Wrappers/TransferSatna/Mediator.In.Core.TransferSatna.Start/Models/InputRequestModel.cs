namespace Mediator.In.Core.TransferSatna.Start.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string SourceDepNum { get; set; }
        public string SenderReturnDepositNumber { get; set; }
        public string Currency { get; set; }
        public string UserId { get; set; }
    }
}