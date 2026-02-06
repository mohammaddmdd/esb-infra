namespace Mediator.In.Core.GetPayaTransactionInformation.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }
        public string EndToEndId { get; set; }
    }
}
