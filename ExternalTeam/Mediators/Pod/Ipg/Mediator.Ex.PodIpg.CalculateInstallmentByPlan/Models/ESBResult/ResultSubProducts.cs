using System.Collections.Generic;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult
{
    public class ResultSubProducts
    {
        public long? Id { get; set; }
        public ResultPreviewInfo PreviewInfo { get; set; }
        public decimal? AvailableCount { get; set; }
        public decimal? Price { get; set; }
        public decimal? Discount { get; set; }
        public List<ResultAttributeValue> AttributeValues { get; set; }
    }
}
