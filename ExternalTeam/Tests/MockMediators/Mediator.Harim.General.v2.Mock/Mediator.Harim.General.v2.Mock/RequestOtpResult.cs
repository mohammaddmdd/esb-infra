using System;

namespace Mediator.Harim.General.v2.Mock
{

    // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
    /// <remarks/>
    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true)]
    [System.Xml.Serialization.XmlRoot("com.fanap.cms.service.valueobjects.OTPGenerationResultVO", Namespace = "", IsNullable = false)]
    public partial class comfanapcmsservicevalueobjectsResponseVO
    {
        /// <remarks/>
        public string rsCode { get; set; }
        /// <remarks/>
        public string message { get; set; }
        /// <remarks/>
        public string inputData { get; set; }
        public string mobileNumber { get; set; }
        public string dataValidUntilTimestamp { get; set; }
        /// <remarks/>
        public object coreRSCode { get; set; }
    }


}
