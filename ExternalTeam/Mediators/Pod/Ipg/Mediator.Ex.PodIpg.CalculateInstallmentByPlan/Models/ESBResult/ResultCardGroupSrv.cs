using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult
{
    public class ResultCardGroupSrv
    {
        public long? Id { get; set; }
        public string Type { get; set; }
        public string PersianName { get; set; }
        public string Code { get; set; }
        public string CardGroupId { get; set; }
        public string CardGroupCode { get; set; }
        public string CreationDate { get; set; }
        public ResultDestUser User { get; set; }
        public decimal? IssueFee { get; set; }
        public decimal? PrintFee { get; set; }
    }
}
