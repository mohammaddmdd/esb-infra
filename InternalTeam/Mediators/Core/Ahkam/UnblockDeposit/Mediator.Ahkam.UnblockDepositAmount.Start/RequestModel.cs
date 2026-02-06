using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Ahkam.UnblockDepositAmount.Start
{
    class RequestModel
    {
        public string Organization { get; set; }
        public string LetterNumber { get; set; }
        public string AccountNumber { get; set; }
        public string PersonType { get; set; }
        public string PersonCode { get; set; }
        public string BlockLetterNumber { get; set; }
        public bool? IsReal { get; set; }
    }
     enum PersonTypes
    {
        [Description("حقیقی")]
        RealPerson = 1,
        [Description("حقوقی")]
        LegalPerson = 2,
        [Description("اتباع خارجی")]
        ForeignPerson = 3,
        [Description("حقوقی خارجی")]
        ForeignLegalPerson = 4
    }
     enum Organizations
    {
        [Description("بانک مرکزی جمهوری اسلامی ایران")]
        CBI = 1,
        [Description("قوه قضائیه")]
        Judiciary = 2
    }
}
