using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace AhkamSoapGenerator.Enums
{
    public enum PersonTypes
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
    public enum Organizations
    {
        [Description("بانک مرکزی جمهوری اسلامی ایران")]
        CBI = 1,
        [Description("قوه قضائیه")]
        Judiciary = 2
    }
}