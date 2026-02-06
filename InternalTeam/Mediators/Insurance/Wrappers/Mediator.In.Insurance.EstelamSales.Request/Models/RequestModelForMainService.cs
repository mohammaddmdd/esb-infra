using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.Insurance.EstelamSales.Request.Models
{
    public class RequestModelForMainService
    {
        
        public string UniqueCode { get; set; }
        public long StartDate { get; set; }
        public long EndDate { get; set; }
        public double CommitmentAmount { get; set; }
        public int TypeId { get; set; }
        public int PlaqueType { get; set; }
        public int UsageCode { get; set; }
        public int? TruckId { get; set; }
        public List<int> IssuancePlanList { get; set; }
        public string AgreementCommitments { get; set; }
      
        public int InsuranceType { get; set; }
        public long PreviousInsuranceEndDate { get; set; }
        public int DiscountPersonYearNumber { get; set; }
        public int DiscountFinancialYearNumber { get; set; }
        public int DiscountPersonYearPercent { get; set; }
        public int DiscountFinancialYearPercent { get; set; }
        public int LastInsuranceDriverDamageStatus { get; set; }
        public int LastInsuranceDamageStatus { get; set; }
        public int DiscountQualify { get; set; } // مشمول تخفیف
        public double LifeCommitmentAmount { get; set; } // تعهد جانی
        public double DriverCommitmentAmount { get; set; } // تعهد سرنشین
        public int ManfactoringCalenderType { get; set; } // تقویم سال ساخت
        public int ManufactoringYear { get; set; } //  سال ساخت

      


    }
}
