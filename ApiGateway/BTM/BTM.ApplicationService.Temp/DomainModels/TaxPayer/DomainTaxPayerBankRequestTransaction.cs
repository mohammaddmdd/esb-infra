

using System.Collections.Generic;

namespace BTM.ApplicationService.Temp.DomainModels.TaxPayer
{
    public class DomainTaxPayerBankRequestTransaction
    {
        public long? BatchSize { get; set; }
        public string NotificationDate { get; set; }
        public string DueDate { get; set; }
        public List<DomainTaxPayerBankRequestDetail> TaxPayerBankRequestDetails { get; set; }
    }
}
