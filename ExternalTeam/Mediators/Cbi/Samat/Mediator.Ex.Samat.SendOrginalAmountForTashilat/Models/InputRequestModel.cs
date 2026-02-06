namespace Mediator.Ex.Samat.SendOrginalAmountForTashilat.Models
{
    public class InputRequest
    {        
        public string BankCode { get; set; }
        
        public string ShobeCode { get; set; }
        
        public string RequestNum { get; set; }
        
        public string ArzCode { get; set; }
        
        public string ArzRate { get; set; }
        
        public string OrginalAmount { get; set; }
        
        public string BenefitAmount { get; set; }
        
        public string VarizDate { get; set; }
       
        public string PaymentAmount { get; set; }
        
        public string PaymentCount { get; set; }
        
        public string VarizType { get; set; }
        
        public string ContractType { get; set; }
    }
}
