using Mediator.CoreCcsInquiry.EstelamChequeDetails;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.CoreCcsInquiry.EstelamChequeDetails
{


    public class Rootobject
    {
        public Data data { get; set; }
        public string code { get; set; }
        public string message { get; set; }
        public object[] errors { get; set; }
    }

    public class Data
    {
        public Returnvalue returnValue { get; set; }
        public bool hasError { get; set; }
        public string errorCode { get; set; }
        public string errorMsg { get; set; }
    }

    public class Returnvalue
    {
        public string name { get; set; }
        public string idno { get; set; }
        public string noSbt { get; set; }
        public string dtSbt { get; set; }
        public string cdSbt { get; set; }
        public NChequeitem[] chequeItem { get; set; }
    }

    public class Chequeitem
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
