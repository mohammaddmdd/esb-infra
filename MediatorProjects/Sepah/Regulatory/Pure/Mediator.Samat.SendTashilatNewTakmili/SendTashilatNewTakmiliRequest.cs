using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Samat.SendTashilatNewTakmili
{
    public class SendTashilatNewTakmiliRequest
    {
        public TashilatNewTakmili tashilatNewTakmili { get; set; }
    }

    public class TashilatNewTakmili
    {
        public string BankPrcnt { get; set; }
        public string BoodjeBand { get; set; }
        public string BoodjeTbsr { get; set; }
        public string BoodjeYear { get; set; }
        public string ConsumeLocCd { get; set; }
        public string EconomicDtl { get; set; }
        public string EconomicPrt { get; set; }
        public string OwnerType { get; set; }
        public string PersonCount { get; set; }
        public string ProgramMade { get; set; }
        public string ProgramNo { get; set; }
        public string QestCount { get; set; }
        public string ReceiveGole { get; set; }
        public string RequestNum { get; set; }
        public string TafkikTas { get; set; }
        public string TarhType { get; set; }
        public string TasResource { get; set; }
        public string UseType { get; set; }

    }
}
