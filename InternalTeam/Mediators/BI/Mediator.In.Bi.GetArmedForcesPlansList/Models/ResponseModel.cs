using System.Collections.Generic;

namespace Mediator.In.Bi.GetArmedForcesPlansList.Models
{
    public class Report
    {
        public string PLAN_CODE { get; set; }
        public string PLAN_NAME { get; set; }
    }

    public class ResponseModel
    {
        public List<Report> Report { get; set; }
    }
}
