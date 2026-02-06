using System;

namespace Fanap.IPG.Common.Models.Payment
{
    public class GetMpayTrxParamsModel
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int TransKind { get; set; }
        public short ReportType { get; set; }
        public string ClientIP { get; set; }
        public string Terminal { get; set; }
        public short AppType { get; set; } 
        public string CardNumber { get; set; } 
    }
}
