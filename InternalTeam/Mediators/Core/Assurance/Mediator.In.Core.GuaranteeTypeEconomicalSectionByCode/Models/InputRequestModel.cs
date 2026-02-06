namespace Mediator.In.Core.GuaranteeTypeEconomicalSectionByCode.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string GuaranteeTypeCode { get; set; }

        public string CurrencySwiftCode { get; set; }
    }
}