namespace Mediator.In.Core.SearchCustomerByNumber.Wrapper.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string CustomerNumber { get; set; }
        public string CustomerType { get; set; }
        public string SenderCustomerNumber { get; set; }
    }
}
