namespace Mediator.In.Core.SearchCustomerByNumberForRisk.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        public string CustomerNumber { get; set; }
    }
}
