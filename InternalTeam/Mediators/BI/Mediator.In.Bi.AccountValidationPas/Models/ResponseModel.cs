using System.Collections.Generic;

namespace Mediator.In.Bi.AccountValidationPas.Models
{
    public class Report
    {
        public string ERROR_DESC { get; set; }
        public string ERROR_CODE { get; set; }
        public string RESPONSE { get; set; }
        public string DEPOSIT_NUMBER { get; set; }
    
    }

    public class ResponseModel
    {
        public List<Report> Report { get; set; }
    }
}
