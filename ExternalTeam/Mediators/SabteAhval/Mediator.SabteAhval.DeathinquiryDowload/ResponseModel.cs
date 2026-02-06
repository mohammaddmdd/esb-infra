using System.Xml.Serialization;

namespace Mediator.SabteAhval.DeathinquiryDownload
{
    //[XmlRoot(ElementName = "data")]
    //public class Data
    //{
    //    [XmlAttribute(AttributeName = "type", Namespace = "http://www.w3.org/2001/XMLSchema-instance")]
    //    public string Type { get; set; }
    //    [XmlText]
    //    public string Text { get; set; }
    //}

    //[XmlRoot(ElementName = "errMsg")]
    //public class ErrMsg
    //{
    //    [XmlAttribute(AttributeName = "nil", Namespace = "http://www.w3.org/2001/XMLSchema-instance")]
    //    public string Nil { get; set; }
    //}

    //[XmlRoot(ElementName = "filename")]
    //public class Filename
    //{
    //    [XmlAttribute(AttributeName = "type", Namespace = "http://www.w3.org/2001/XMLSchema-instance")]
    //    public string Type { get; set; }
    //    [XmlText]
    //    public string Text { get; set; }
    //}

    //[XmlRoot(ElementName = "index")]
    //public class Index
    //{
    //    [XmlAttribute(AttributeName = "type", Namespace = "http://www.w3.org/2001/XMLSchema-instance")]
    //    public string Type { get; set; }
    //    [XmlText]
    //    public string Text { get; set; }
    //}

    //[XmlRoot(ElementName = "result")]
    //public class Result
    //{
    //    [XmlElement(ElementName = "data")]
    //    public string Data { get; set; }
    //    [XmlElement(ElementName = "errMsg")]
    //    public ErrMsg ErrMsg { get; set; }
    //    [XmlElement(ElementName = "filename")]
    //    public Filename Filename { get; set; }
    //    [XmlElement(ElementName = "index")]
    //    public Index Index { get; set; }
    //    [XmlAttribute(AttributeName = "n1", Namespace = "http://www.w3.org/2000/xmlns/")]
    //    public string N1 { get; set; }
    //    [XmlAttribute(AttributeName = "type", Namespace = "http://www.w3.org/2001/XMLSchema-instance")]
    //    public string Type { get; set; }
    //}

    //[XmlRoot(ElementName = "downloadResponse", Namespace = "http://web")]
    //public class DownloadResponse
    //{
    //    [XmlElement(ElementName = "result")]
    //    public Result Result { get; set; }
    //    [XmlAttribute(AttributeName = "m", Namespace = "http://www.w3.org/2000/xmlns/")]
    //    public string M { get; set; }
    //}

    //[XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    //public class Body
    //{
    //    [XmlElement(ElementName = "downloadResponse", Namespace = "http://web")]
    //    public DownloadResponse DownloadResponse { get; set; }
    //    [XmlAttribute(AttributeName = "encodingStyle", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    //    public string EncodingStyle { get; set; }
    //}

    //[XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    //public class Envelope
    //{
    //    [XmlElement(ElementName = "Header", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    //    public string Header { get; set; }
    //    [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    //    public Body Body { get; set; }
    //    [XmlAttribute(AttributeName = "env", Namespace = "http://www.w3.org/2000/xmlns/")]
    //    public string Env { get; set; }
    //    [XmlAttribute(AttributeName = "xsi", Namespace = "http://www.w3.org/2000/xmlns/")]
    //    public string Xsi { get; set; }
    //    [XmlAttribute(AttributeName = "soapenc", Namespace = "http://www.w3.org/2000/xmlns/")]
    //    public string Soapenc { get; set; }
    //    [XmlAttribute(AttributeName = "xsd", Namespace = "http://www.w3.org/2000/xmlns/")]
    //    public string Xsd { get; set; }
    //}




    // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://schemas.xmlsoap.org/soap/envelope/", IsNullable = false)]
    public partial class Envelope
    {

        private object headerField;

        private EnvelopeBody bodyField;

        /// <remarks/>
        public object Header
        {
            get
            {
                return this.headerField;
            }
            set
            {
                this.headerField = value;
            }
        }

        /// <remarks/>
        public EnvelopeBody Body
        {
            get
            {
                return this.bodyField;
            }
            set
            {
                this.bodyField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public partial class EnvelopeBody
    {

        private downloadResponse downloadResponseField;

        private string encodingStyleField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "http://web")]
        public downloadResponse downloadResponse
        {
            get
            {
                return this.downloadResponseField;
            }
            set
            {
                this.downloadResponseField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute(Form = System.Xml.Schema.XmlSchemaForm.Qualified)]
        public string encodingStyle
        {
            get
            {
                return this.encodingStyleField;
            }
            set
            {
                this.encodingStyleField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://web")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://web", IsNullable = false)]
    public partial class downloadResponse
    {

        private result resultField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "")]
        public result result
        {
            get
            {
                return this.resultField;
            }
            set
            {
                this.resultField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "java:web.info", IsNullable = false)]
    public partial class result
    {

        private string dataField;

        private object errMsgField;

        private byte filenameField;

        private byte indexField;

        /// <remarks/>
        public string data
        {
            get
            {
                return this.dataField;
            }
            set
            {
                this.dataField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public object errMsg
        {
            get
            {
                return this.errMsgField;
            }
            set
            {
                this.errMsgField = value;
            }
        }

        /// <remarks/>
        public byte filename
        {
            get
            {
                return this.filenameField;
            }
            set
            {
                this.filenameField = value;
            }
        }

        /// <remarks/>
        public byte index
        {
            get
            {
                return this.indexField;
            }
            set
            {
                this.indexField = value;
            }
        }
    }

}
