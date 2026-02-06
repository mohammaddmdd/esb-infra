
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "http://schemas.xmlsoap.org/soap/envelope/", IsNullable = false)]
public partial class Envelope
{

    private EnvelopeBody bodyField;

     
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

 
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
public partial class EnvelopeBody
{

    private EnvelopeBodyFault faultField;

    private InwayReceiveResponse inwayReceiveResponseField;

     
    public EnvelopeBodyFault Fault
    {
        get
        {
            return this.faultField;
        }
        set
        {
            this.faultField = value;
        }
    }

     
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "http://tempuri.org/")]
    public InwayReceiveResponse InwayReceiveResponse
    {
        get
        {
            return this.inwayReceiveResponseField;
        }
        set
        {
            this.inwayReceiveResponseField = value;
        }
    }
}

 
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
public partial class EnvelopeBodyFault
{

    private string faultcodeField;

    private faultstring faultstringField;

    private detail detailField;

     
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "")]
    public string faultcode
    {
        get
        {
            return this.faultcodeField;
        }
        set
        {
            this.faultcodeField = value;
        }
    }

     
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "")]
    public faultstring faultstring
    {
        get
        {
            return this.faultstringField;
        }
        set
        {
            this.faultstringField = value;
        }
    }

     
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "")]
    public detail detail
    {
        get
        {
            return this.detailField;
        }
        set
        {
            this.detailField = value;
        }
    }
}

 
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
public partial class faultstring
{

    private string langField;

     
    [System.Xml.Serialization.XmlAttributeAttribute(Form = System.Xml.Schema.XmlSchemaForm.Qualified, Namespace = "http://www.w3.org/XML/1998/namespace")]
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

 
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
public partial class detail
{

    private SinapException sinapExceptionField;

     
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Exception")]
    public SinapException SinapException
    {
        get
        {
            return this.sinapExceptionField;
        }
        set
        {
            this.sinapExceptionField = value;
        }
    }
}

 
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Exception")]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Exception", IsNullable = false)]
public partial class SinapException
{

    private long? errorCodeField;

    private string errorMessageField;

    private string idField;

    private string paramNameField;

    private string paramValueField;

    private System.DateTime raisedTimeField;

     
    public long? ErrorCode
    {
        get
        {
            return this.errorCodeField;
        }
        set
        {
            this.errorCodeField = value;
        }
    }

     
    public string ErrorMessage
    {
        get
        {
            return this.errorMessageField;
        }
        set
        {
            this.errorMessageField = value;
        }
    }

     
    public string Id
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

     
    public string ParamName
    {
        get
        {
            return this.paramNameField;
        }
        set
        {
            this.paramNameField = value;
        }
    }

     
    public string ParamValue
    {
        get
        {
            return this.paramValueField;
        }
        set
        {
            this.paramValueField = value;
        }
    }

     
    public System.DateTime RaisedTime
    {
        get
        {
            return this.raisedTimeField;
        }
        set
        {
            this.raisedTimeField = value;
        }
    }
}

 
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://tempuri.org/")]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "http://tempuri.org/", IsNullable = false)]
public partial class InwayReceiveResponse
{

    private string inwayReceiveResultField;

     
    public string InwayReceiveResult
    {
        get
        {
            return this.inwayReceiveResultField;
        }
        set
        {
            this.inwayReceiveResultField = value;
        }
    }
}

