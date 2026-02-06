using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.CoreCcsInquiry.EstelamChequeDetails
{

    public class NRootobject
    {
        public NChequedetailsinfo chequeDetailsInfo { get; set; }
        public bool hasBouncedCheque { get; set; }
        public int bouncedChequeCount { get; set; }
        public string code { get; set; }
        public string message { get; set; }
        public object errors { get; set; }
    }

    public class NChequedetailsinfo
    {
        public string name { get; set; }
        public string idno { get; set; }
        public string noSbt { get; set; }
        public string dtSbt { get; set; }
        public string cdSbt { get; set; }
        public NChequeitem[] chequeItem { get; set; }
        public bool hasError { get; set; }
        public string errorCode { get; set; }
        public string errorMsg { get; set; }
    }

    public class NChequeitem
    {
        public string idchq { get; set; }
        public string cdbnk { get; set; }
        public string cdshb { get; set; }
        public string desc { get; set; }
        public string accntno { get; set; }
        public string nochq { get; set; }
        public decimal amchq { get; set; }
        public string dtchq { get; set; }
        public string bckdtchq { get; set; }
        public string cdarz { get; set; }
        public string convrate { get; set; }
    }

}
