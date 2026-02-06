using System.Xml.Serialization;
using System;

namespace Mediator.Ex.Sinap.InwayInsert.Models
{

    [SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    [XmlRootAttribute(Namespace = "http://schemas.xmlsoap.org/soap/envelope/", IsNullable = false)]
    public partial class Envelope
    {

        private EnvelopeBody bodyField;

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

    [SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public partial class EnvelopeBody
    {

        private EnvelopeBodyFault FaultField;

        private InwayInsertResponse inwayInsertResponseField;

        public EnvelopeBodyFault Fault
        {
            get
            {
                return this.FaultField;
            }
            set
            {
                this.FaultField = value;
            }
        }

        [XmlElementAttribute(Namespace = "http://tempuri.org/")]
        public InwayInsertResponse InwayInsertResponse
        {
            get
            {
                return this.inwayInsertResponseField;
            }
            set
            {
                this.inwayInsertResponseField = value;
            }
        }
    }

    [SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public partial class EnvelopeBodyFault
    {

        private string FaultCodeField;

        private Faultstring FaultStringField;

        private Detail DetailField;

        [XmlElementAttribute(Namespace = "")]
        public string faultcode
        {
            get
            {
                return this.FaultCodeField;
            }
            set
            {
                this.FaultCodeField = value;
            }
        }

        [XmlElementAttribute(Namespace = "")]
        public Faultstring faultstring
        {
            get
            {
                return this.FaultStringField;
            }
            set
            {
                this.FaultStringField = value;
            }
        }

        [XmlElementAttribute(Namespace = "")]
        public Detail detail
        {
            get
            {
                return this.DetailField;
            }
            set
            {
                this.DetailField = value;
            }
        }
    }

    
    [SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [XmlTypeAttribute(AnonymousType = true)]
    [XmlRootAttribute(Namespace = "", IsNullable = false)]
    public partial class Faultstring
    {

        private string langField;

        [XmlAttributeAttribute(Form = System.Xml.Schema.XmlSchemaForm.Qualified, Namespace = "http://www.w3.org/XML/1998/namespace")]
        public string lang
        {
            get
            {
                return this.langField;
            }
            set
            {
                this.langField = value;
            }
        }
    }

    [SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [XmlTypeAttribute(AnonymousType = true)]
    [XmlRootAttribute(Namespace = "", IsNullable = false)]
    public partial class Detail
    {

        private SinapException SinapExceptionField;

        [XmlElementAttribute(Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Exception")]
        public SinapException SinapException
        {
            get
            {
                return this.SinapExceptionField;
            }
            set
            {
                this.SinapExceptionField = value;
            }
        }
    }

    [SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Exception")]
    [XmlRootAttribute(Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Exception", IsNullable = false)]
    public partial class SinapException
    {

        private long? ErrorCodeField;

        private string ErrorMessageField;

        private string IdField;

        private string ParamNameField;

        private string ParamValueField;

        private System.DateTime RaisedTimeField;

        
        public long? ErrorCode
        {
            get
            {
                return this.ErrorCodeField;
            }
            set
            {
                this.ErrorCodeField = value;
            }
        }

        
        public string ErrorMessage
        {
            get
            {
                return this.ErrorMessageField;
            }
            set
            {
                this.ErrorMessageField = value;
            }
        }

        
        public string Id
        {
            get
            {
                return this.IdField;
            }
            set
            {
                this.IdField = value;
            }
        }

        public string ParamName
        {
            get
            {
                return this.ParamNameField;
            }
            set
            {
                this.ParamNameField = value;
            }
        }

        public string ParamValue
        {
            get
            {
                return this.ParamValueField;
            }
            set
            {
                this.ParamValueField = value;
            }
        }

        public System.DateTime RaisedTime
        {
            get
            {
                return this.RaisedTimeField;
            }
            set
            {
                this.RaisedTimeField = value;
            }
        }
    }

    [SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [XmlTypeAttribute(AnonymousType = true, Namespace = "http://tempuri.org/")]
    [XmlRootAttribute(Namespace = "http://tempuri.org/", IsNullable = false)]
    public partial class InwayInsertResponse
    {

        private string inwayInsertResultField;

        /// <remarks/>
        public string InwayInsertResult
        {
            get
            {
                return this.inwayInsertResultField;
            }
            set
            {
                this.inwayInsertResultField = value;
            }
        }
    }
}
