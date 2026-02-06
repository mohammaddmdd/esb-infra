namespace Mediator.In.Core.CreateToGrantLoan.Start.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string RequestNumberForSamat { get; set; }
    }
}
