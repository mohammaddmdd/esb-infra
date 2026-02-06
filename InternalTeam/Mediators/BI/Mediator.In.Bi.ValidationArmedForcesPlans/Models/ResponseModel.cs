using System.Collections.Generic;

namespace Mediator.In.Bi.ValidationArmedForcesPlans.Models
{
    public class Report
    {
        public string ERROR_CODE { get; set; }
        public string ERROR_DESC { get; set; }
        public bool? RESULT { get; set; }
    }

    public class ResponseModel
    {
        public List<Report> Report { get; set; }
    }
}
