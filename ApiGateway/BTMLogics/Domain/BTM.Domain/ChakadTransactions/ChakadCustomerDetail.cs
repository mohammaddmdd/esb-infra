using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BTM.Domain.ChakadTransactions
{
    public class ChakadCustomerDetail
    {
        [Key]
        public int Id { get; set; }

        public string CustomerType { get; set; }
        
        public string ShahabId { get; set; }

        public string IdCode { get; set; }

        public int? IdType { get; set; }

        public string Name { get; set; }

        public int? LegalStamp { get; set; }

        public DateTime? BaseDateTime { get; set; }

        public string ServiceName { get; set; }

        public int? ActivationId { get; set; }

        public int? ChequeIssueId { get; set; }        

        [ForeignKey("ActivationId")]
        public virtual ChakadActivationTransaction ChakadActivation { get; set; }

        [ForeignKey("ChequeIssueId")]
        public virtual ChakadChequeIssueTransaction ChakadChequeIssue { get; set; }
    }
}
