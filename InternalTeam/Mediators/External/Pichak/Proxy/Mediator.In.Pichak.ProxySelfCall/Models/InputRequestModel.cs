namespace Mediator.In.Pichak.ProxySelfCall.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string BankCode { get; set; }
    }
}