
namespace BTM.ApplicationService.Temp.DomainModels.TaxPayer
{
    public class DomainTaxPayerBankRequestDetail
    {
        public long? IdentityNumber { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string NationalId { get; set; }
        public string NameFamily { get; set; }
        public string PersonType { get; set; }
        //  public string Description { get; set; }
    }
}
