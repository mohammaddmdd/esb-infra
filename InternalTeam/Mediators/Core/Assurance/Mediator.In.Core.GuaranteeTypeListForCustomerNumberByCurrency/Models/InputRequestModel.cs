namespace Mediator.In.Core.GuaranteeTypeListForCustomerNumberByCurrency.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string CustomerNumber { get; set; }
        public string CurrencySwiftCode { get; set; }

    }
}

