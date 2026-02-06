using System.Collections.Generic;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult
{
    public class ResultProductShortSrv
    {
        public long? Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal? Price { get; set; }
        public List<ResultAttributeValue> AttributeValues { get; set; }
        public string TemplateCode { get; set; }
        public ResultCurrency Currency { get; set; }
        public ResultBusiness Business { get; set; }
    }
}
