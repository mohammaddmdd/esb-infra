namespace Mediator.In.Core.OpeningLongTermDeposit.Start.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        public List<string> NewSignatures { get; set; }
    }
}