namespace Mediator.In.Core.IsSelfTransfer.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string DestinationIban { get; set; }
        public string DestionationDepNum { get; set; }
        public string DestinationDepNum { get; set; }

        public string CustomerType { get; set; }

        public string NationalCode { get; set; }
        public string SenderNationalCode { get; set; }
    }
}
