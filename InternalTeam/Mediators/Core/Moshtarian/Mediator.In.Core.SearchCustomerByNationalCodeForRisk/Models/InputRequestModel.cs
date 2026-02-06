namespace Mediator.In.Core.SearchCustomerByNationalCodeForRisk.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        public string NationalCode { get; set; }
    }
}