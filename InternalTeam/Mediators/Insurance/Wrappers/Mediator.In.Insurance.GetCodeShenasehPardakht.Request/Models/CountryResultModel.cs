using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Insurance.GetCodeShenasehPardakht.Request.Models
{
    internal class CountryResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<Country> ResultData { get; set; }
    }
    public class Country
    {
        public int? CountryCode { get; set; }
        public string CountryName { get; set; }
        public int? CentralInsuranceCode { get; set; }
    }
}
