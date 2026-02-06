using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Insurance.GetCodeShenasehPardakht.Request.Models
{
    internal class InsuranceCompanyResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<InsuranceCompany> ResultData { get; set; }
    }
    public class InsuranceCompany
    {
        public int InsuranceCompanyCode { get; set; }
        public string InsuranceCompanyName { get; set; }
        public int? CentralInsuranceCode { get; set; }
    }
}
