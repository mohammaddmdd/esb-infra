namespace Mediator.In.Core.SearchCustomerByNumberForRisk.Start.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        public string CustomerNumber { get; set; }

        public string NationalCode { get; set; }

    }
}
