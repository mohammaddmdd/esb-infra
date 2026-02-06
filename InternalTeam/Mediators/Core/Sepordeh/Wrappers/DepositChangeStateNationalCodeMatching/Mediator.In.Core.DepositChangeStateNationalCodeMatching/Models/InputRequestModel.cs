namespace Mediator.In.Core.DepositChangeStateNationalCodeMatching.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string NationalId { get; set; }
        public string DepositNumber { get; set; }
    }
}
