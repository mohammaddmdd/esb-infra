using System.Collections.Generic;

namespace Mediator.In.Charging.ChargeInfo.Models
{
    public class ResponseModel
    {
        public string Guid { get; set; }
        public string RsCode { get; set; }
        public string Error { get; set; }
        public string ProductItems { get; set; }

    }
    public class ProductItem
    {
        public string OperatorId { get; set; }
        public string Amount { get; set; }
        public string Description { get; set; }

    }
}
