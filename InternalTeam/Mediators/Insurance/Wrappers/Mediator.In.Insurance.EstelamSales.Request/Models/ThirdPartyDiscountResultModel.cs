
using System.Collections.Generic;

namespace Mediator.In.Insurance.EstelamSales.Request.Models
{
    internal class ThirdPartyDiscountResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ThirdPartyDiscount> ResultData { get; set; }

        
    }

    public class ThirdPartyDiscount
    {
        public int DiscountStatus { get; set; }
        public string DiscountStatusTitle { get; set; }
        public int DriverDamage { get; set; }
        public int LifeDamageNumber { get; set; }
        public int FinancialDamageNumber { get; set; }
        public int DriverDamageNumber { get; set; }

         
    }
}
 