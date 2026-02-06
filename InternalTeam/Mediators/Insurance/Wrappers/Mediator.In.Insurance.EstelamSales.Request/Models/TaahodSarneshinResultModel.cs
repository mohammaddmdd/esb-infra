using System.Collections.Generic;

namespace Mediator.In.Insurance.EstelamSales.Request.Models
{
    public class TaahodSarneshinResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<TaahodSarneshin> ResultData { get; set; }
    }
    public class TaahodSarneshin
    {
        public double CommitmentAmount { get; set; }
        public string Currency { get; set; }
    }
}
