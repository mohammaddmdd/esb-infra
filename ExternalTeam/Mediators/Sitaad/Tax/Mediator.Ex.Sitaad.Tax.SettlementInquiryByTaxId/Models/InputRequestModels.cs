namespace Mediator.Ex.Sitaad.Tax.SettlementInquiryByTaxId.Models
{
    public interface IRequestBody { }
    public class InputRequest : IRequestBody
    {
        public string TaxId { get; set; }
    }
}
