using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models.ResultModels
{
    public class ResultProductShortSrv
    {        
        public long? Id { get; set; }
        
        public string Name { get; set; }
        
        public string Description { get; set; }
        
        public decimal? Price { get; set; }
        
        public List<ResultAttributeValueSrv> AttributeValues { get; set; }
        
        public string TemplateCode { get; set; }
        
        public ResultCurrencySrv Currency { get; set; }
        
        public ResultBusinessSoftSrv Business { get; set; }
    }
}
