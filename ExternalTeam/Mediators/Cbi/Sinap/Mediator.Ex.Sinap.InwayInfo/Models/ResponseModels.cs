
using Mediator.Ex.Sinap.InwayInfo.Models.SubModels;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Xml.Serialization;

[System.SerializableAttribute()]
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

 
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
public partial class EnvelopeBody
{

    private EnvelopeBodyFault faultField;

    
    private InwayGetResponse inwayGetResponseField;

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
    public InwayGetResponse InwayGetResponse
    {
        get
        {
            return this.inwayGetResponseField;
        }
        set
        {
            this.inwayGetResponseField = value;
        }
    }
}

 
[System.SerializableAttribute()]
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

 
[System.SerializableAttribute()]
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


[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[XmlTypeAttribute(AnonymousType = true, Namespace = "http://tempuri.org/")]
[XmlRootAttribute(Namespace = "http://tempuri.org/", IsNullable = false)]
public partial class InwayGetResponse
{

    private InwayGetResult inwayGetResultField;

    
    public InwayGetResult InwayGetResult
    {
        get
        {
            return this.inwayGetResultField;
        }
        set
        {
            this.inwayGetResultField = value;
        }
    }
}


[System.SerializableAttribute()]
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

 
[System.SerializableAttribute()]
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
[XmlTypeAttribute(AnonymousType = true, Namespace = "http://tempuri.org/")]
[XmlRootAttribute(Namespace = "http://tempuri.org/", IsNullable = false)]
public partial class InwayGetListResponse
{

    private InwayGetListResult inwayGetListResultField;

     
    public InwayGetListResult InwayGetListResult
    {
        get
        {
            return this.inwayGetListResultField;
        }
        set
        {
            this.inwayGetListResultField = value;
        }
    }
}

 
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[XmlTypeAttribute(AnonymousType = true, Namespace = "http://tempuri.org/")]
public partial class InwayGetListResult
{

    private InwayGetResult inwayInfoField;

     
    [XmlElementAttribute(Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Model")]
    public InwayGetResult InwayInfo
    {
        get
        {
            return this.inwayInfoField;
        }
        set
        {
            this.inwayInfoField = value;
        }
    }
}

 
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Model")]
[XmlRootAttribute(Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Model", IsNullable = false)]
public partial class InwayGetResult
{

    private long? bankNoteTahdastField;

    private long? coinTahdastField;

    private string destinationBranchField;

    private InwayItemList inwayItemListField;

    private string receivingDateField;

    private string sendingDateField;

    private string sourceBranchField;

    private string trackingCodeField;

    private string transporterFNameField;

    private string transporterLNameField;

    private string transporterNationalCodeField;

     
    public long? BankNoteTahdast
    {
        get
        {
            return this.bankNoteTahdastField;
        }
        set
        {
            this.bankNoteTahdastField = value;
        }
    }

     
    public long? CoinTahdast
    {
        get
        {
            return this.coinTahdastField;
        }
        set
        {
            this.coinTahdastField = value;
        }
    }

     
    public string DestinationBranch
    {
        get
        {
            return this.destinationBranchField;
        }
        set
        {
            this.destinationBranchField = value;
        }
    }

     
    public InwayItemList InwayItemList
    {
        get
        {
            return this.inwayItemListField;
        }
        set
        {
            this.inwayItemListField = value;
        }
    }

     
    public string ReceivingDate
    {
        get
        {
            return this.receivingDateField;
        }
        set
        {
            this.receivingDateField = value;
        }
    }

     
    public string SendingDate
    {
        get
        {
            return this.sendingDateField;
        }
        set
        {
            this.sendingDateField = value;
        }
    }

     
    public string SourceBranch
    {
        get
        {
            return this.sourceBranchField;
        }
        set
        {
            this.sourceBranchField = value;
        }
    }

     
    public string TrackingCode
    {
        get
        {
            return this.trackingCodeField;
        }
        set
        {
            this.trackingCodeField = value;
        }
    }

     
    public string TransporterFName
    {
        get
        {
            return this.transporterFNameField;
        }
        set
        {
            this.transporterFNameField = value;
        }
    }

     
    public string TransporterLName
    {
        get
        {
            return this.transporterLNameField;
        }
        set
        {
            this.transporterLNameField = value;
        }
    }

     
    public string TransporterNationalCode
    {
        get
        {
            return this.transporterNationalCodeField;
        }
        set
        {
            this.transporterNationalCodeField = value;
        }
    }
}

 
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Model")]
public partial class InwayItemList
{
    [XmlElement(ElementName = "InwayItem", Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Model")]
    public List<InwayItemResponse> InwayItem { get; set; }
}


