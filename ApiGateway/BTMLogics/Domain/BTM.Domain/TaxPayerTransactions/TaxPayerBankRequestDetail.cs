using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BTM.Domain.TaxPayerTransactions
{
    public class TaxPayerBankRequestDetail
    {
        [Key]
        public int Id { get; set; }
        public long? IdentityNumber { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string NationalId { get; set; }
        public string NameFamily { get; set; }
        public string PersonType { get; set; }
        //public string Description { get; set; }

        public int TaxPayerBankRequestId { get; set; }

        [ForeignKey("TaxPayerBankRequestId")]
        public virtual TaxPayerBankRequestTransaction TaxPayerBankRequest { get; set; }
    }
}
