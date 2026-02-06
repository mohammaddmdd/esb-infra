namespace Mediator.In.Core.GuaranteeFileCashDepositCurrencyListByCustomerNumber.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string CustomerNumber { get; set; }
    }
}