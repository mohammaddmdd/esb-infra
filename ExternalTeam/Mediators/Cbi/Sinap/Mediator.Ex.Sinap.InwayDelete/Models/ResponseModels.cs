using System;
using System.Xml.Serialization;

[SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
[XmlRootAttribute(Namespace = "http://schemas.xmlsoap.org/soap/envelope/", IsNullable = false)]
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

[SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
public partial class EnvelopeBody
{

    private EnvelopeBodyFault faultField;

    private InwayDeleteResponse inwayDeleteResponseField;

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

    [XmlElementAttribute(Namespace = "http://tempuri.org/")]
    public InwayDeleteResponse InwayDeleteResponse
    {
        get
        {
            return this.inwayDeleteResponseField;
        }
        set
        {
            this.inwayDeleteResponseField = value;
        }
    }
}

[SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
public partial class EnvelopeBodyFault
{

    private string faultcodeField;

    private faultstring faultstringField;

    private detail detailField;

    [XmlElementAttribute(Namespace = "")]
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

    [XmlElementAttribute(Namespace = "")]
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

    
    [XmlElementAttribute(Namespace = "")]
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


[SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[XmlTypeAttribute(AnonymousType = true)]
[XmlRootAttribute(Namespace = "", IsNullable = false)]
public partial class faultstring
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
public partial class detail
{

    private SinapException sinapExceptionField;

    [XmlElementAttribute(Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Exception")]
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

[SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Exception")]
[XmlRootAttribute(Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Exception", IsNullable = false)]
public partial class SinapException
{

    private long? errorCodeField;

    private string errorMessageField;

    private string idField;

    private string paramNameField;

    private string paramValueField;

    private DateTime raisedTimeField;

    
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

    
    public DateTime RaisedTime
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


[SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[XmlTypeAttribute(AnonymousType = true, Namespace = "http://tempuri.org/")]
[XmlRootAttribute(Namespace = "http://tempuri.org/", IsNullable = false)]
public partial class InwayDeleteResponse
{
    private string inwayDeleteResultField;

    public string InwayDeleteResult
    {
        get
        {
            return this.inwayDeleteResultField;
        }
        set
        {
            this.inwayDeleteResultField = value;
        }
    }
}

