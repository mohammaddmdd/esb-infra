namespace Mediator.In.InternalServices.CustomerSignatureChange.SelfCall.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public List<string> NewSignatures { get; set; }
    }
}
