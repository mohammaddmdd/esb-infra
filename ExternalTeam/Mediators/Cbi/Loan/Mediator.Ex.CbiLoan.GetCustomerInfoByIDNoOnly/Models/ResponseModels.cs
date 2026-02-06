
namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoOnly.Models;

// NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "http://schemas.xmlsoap.org/soap/envelope/", IsNullable = false)]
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

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
public partial class EnvelopeBody
{

    private GetCustomerInfoByIDNoOnlyResponse getCustomerInfoByIDNoOnlyResponseField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "http://tempuri.org/")]
    public GetCustomerInfoByIDNoOnlyResponse GetCustomerInfoByIDNoOnlyResponse
    {
        get
        {
            return this.getCustomerInfoByIDNoOnlyResponseField;
        }
        set
        {
            this.getCustomerInfoByIDNoOnlyResponseField = value;
        }
    }
}

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://tempuri.org/")]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "http://tempuri.org/", IsNullable = false)]
public partial class GetCustomerInfoByIDNoOnlyResponse
{

    private CustomerInfo[] getCustomerInfoByIDNoOnlyResultField;

    /// <remarks/>
    [System.Xml.Serialization.XmlArrayItemAttribute("CustomerInfo", Namespace = "http://schemas.datacontract.org/2004/07/VEServices", IsNullable = false)]
    public CustomerInfo[] GetCustomerInfoByIDNoOnlyResult
    {
        get
        {
            return this.getCustomerInfoByIDNoOnlyResultField;
        }
        set
        {
            this.getCustomerInfoByIDNoOnlyResultField = value;
        }
    }
}

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "http://schemas.datacontract.org/2004/07/VEServices", IsNullable = false)]
public partial class CustomerInfo
{

    private string amountField;

    private string bnkCDField;

    private string bnkNameField;

    private string brDTField;

    private string brLocField;

    private string brNoField;

    private string cityCDField;

    private string cityNameField;

    private string cstmrIDField;

    private string descriptionField;

    private string errorMsgField;

    private string fNameField;

    private string fatherField;

    private string ghrDTField;

    private string iDNoField;

    private string iDNo2Field;

    private string isarSTField;

    private string isarSTEstlmTimeField;

    private string isarSTResultField;

    private string isarSTResultCodeField;

    private string lNameField;

    private string marrDTField;

    private string mobileNoField;

    private string modifyDTField;

    private string regionCDField;

    private string rejectsField;

    private string reqIDField;

    private string sexField;

    private string shbCDField;

    private string shbDateField;

    private string shbReceptionDTField;

    private string stateCDField;

    private string stateNameField;

    private string statusField;

    private string suggShbField;

    private string teh_STField;

    private string telNoField;

    private string traceCDField;

    private string zipCDField;

    private string addressField;

    private string cDateField;

    private string cTimeField;

    /// <remarks/>
    public string Amount
    {
        get
        {
            return this.amountField;
        }
        set
        {
            this.amountField = value;
        }
    }

    /// <remarks/>
    public string BnkCD
    {
        get
        {
            return this.bnkCDField;
        }
        set
        {
            this.bnkCDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
    public string BnkName
    {
        get
        {
            return this.bnkNameField;
        }
        set
        {
            this.bnkNameField = value;
        }
    }

    /// <remarks/>
    public string BrDT
    {
        get
        {
            return this.brDTField;
        }
        set
        {
            this.brDTField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
    public string BrLoc
    {
        get
        {
            return this.brLocField;
        }
        set
        {
            this.brLocField = value;
        }
    }

    /// <remarks/>
    public string BrNo
    {
        get
        {
            return this.brNoField;
        }
        set
        {
            this.brNoField = value;
        }
    }

    /// <remarks/>
    public string CityCD
    {
        get
        {
            return this.cityCDField;
        }
        set
        {
            this.cityCDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
    public string CityName
    {
        get
        {
            return this.cityNameField;
        }
        set
        {
            this.cityNameField = value;
        }
    }

    /// <remarks/>
    public string CstmrID
    {
        get
        {
            return this.cstmrIDField;
        }
        set
        {
            this.cstmrIDField = value;
        }
    }

    /// <remarks/>
    public string Description
    {
        get
        {
            return this.descriptionField;
        }
        set
        {
            this.descriptionField = value;
        }
    }

    /// <remarks/>
    public string ErrorMsg
    {
        get
        {
            return this.errorMsgField;
        }
        set
        {
            this.errorMsgField = value;
        }
    }

    /// <remarks/>
    public string FName
    {
        get
        {
            return this.fNameField;
        }
        set
        {
            this.fNameField = value;
        }
    }

    /// <remarks/>
    public string Father
    {
        get
        {
            return this.fatherField;
        }
        set
        {
            this.fatherField = value;
        }
    }

    /// <remarks/>
    public string GhrDT
    {
        get
        {
            return this.ghrDTField;
        }
        set
        {
            this.ghrDTField = value;
        }
    }

    /// <remarks/>
    public string IDNo
    {
        get
        {
            return this.iDNoField;
        }
        set
        {
            this.iDNoField = value;
        }
    }

    /// <remarks/>
    public string IDNo2
    {
        get
        {
            return this.iDNo2Field;
        }
        set
        {
            this.iDNo2Field = value;
        }
    }

    /// <remarks/>
    public string IsarST
    {
        get
        {
            return this.isarSTField;
        }
        set
        {
            this.isarSTField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
    public string IsarSTEstlmTime
    {
        get
        {
            return this.isarSTEstlmTimeField;
        }
        set
        {
            this.isarSTEstlmTimeField = value;
        }
    }

    /// <remarks/>
    public string IsarSTResult
    {
        get
        {
            return this.isarSTResultField;
        }
        set
        {
            this.isarSTResultField = value;
        }
    }

    /// <remarks/>
    public string IsarSTResultCode
    {
        get
        {
            return this.isarSTResultCodeField;
        }
        set
        {
            this.isarSTResultCodeField = value;
        }
    }

    /// <remarks/>
    public string LName
    {
        get
        {
            return this.lNameField;
        }
        set
        {
            this.lNameField = value;
        }
    }

    /// <remarks/>
    public string MarrDT
    {
        get
        {
            return this.marrDTField;
        }
        set
        {
            this.marrDTField = value;
        }
    }

    /// <remarks/>
    public string MobileNo
    {
        get
        {
            return this.mobileNoField;
        }
        set
        {
            this.mobileNoField = value;
        }
    }

    /// <remarks/>
    public string ModifyDT
    {
        get
        {
            return this.modifyDTField;
        }
        set
        {
            this.modifyDTField = value;
        }
    }

    /// <remarks/>
    public string RegionCD
    {
        get
        {
            return this.regionCDField;
        }
        set
        {
            this.regionCDField = value;
        }
    }

    /// <remarks/>
    public string Rejects
    {
        get
        {
            return this.rejectsField;
        }
        set
        {
            this.rejectsField = value;
        }
    }

    /// <remarks/>
    public string ReqID
    {
        get
        {
            return this.reqIDField;
        }
        set
        {
            this.reqIDField = value;
        }
    }

    /// <remarks/>
    public string Sex
    {
        get
        {
            return this.sexField;
        }
        set
        {
            this.sexField = value;
        }
    }

    /// <remarks/>
    public string ShbCD
    {
        get
        {
            return this.shbCDField;
        }
        set
        {
            this.shbCDField = value;
        }
    }

    /// <remarks/>
    public string ShbDate
    {
        get
        {
            return this.shbDateField;
        }
        set
        {
            this.shbDateField = value;
        }
    }

    /// <remarks/>
    public string ShbReceptionDT
    {
        get
        {
            return this.shbReceptionDTField;
        }
        set
        {
            this.shbReceptionDTField = value;
        }
    }

    /// <remarks/>
    public string StateCD
    {
        get
        {
            return this.stateCDField;
        }
        set
        {
            this.stateCDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
    public string StateName
    {
        get
        {
            return this.stateNameField;
        }
        set
        {
            this.stateNameField = value;
        }
    }

    /// <remarks/>
    public string Status
    {
        get
        {
            return this.statusField;
        }
        set
        {
            this.statusField = value;
        }
    }

    /// <remarks/>
    public string SuggShb
    {
        get
        {
            return this.suggShbField;
        }
        set
        {
            this.suggShbField = value;
        }
    }

    /// <remarks/>
    public string Teh_ST
    {
        get
        {
            return this.teh_STField;
        }
        set
        {
            this.teh_STField = value;
        }
    }

    /// <remarks/>
    public string TelNo
    {
        get
        {
            return this.telNoField;
        }
        set
        {
            this.telNoField = value;
        }
    }

    /// <remarks/>
    public string TraceCD
    {
        get
        {
            return this.traceCDField;
        }
        set
        {
            this.traceCDField = value;
        }
    }

    /// <remarks/>
    public string ZipCD
    {
        get
        {
            return this.zipCDField;
        }
        set
        {
            this.zipCDField = value;
        }
    }

    /// <remarks/>
    public string address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    public string cDate
    {
        get
        {
            return this.cDateField;
        }
        set
        {
            this.cDateField = value;
        }
    }

    /// <remarks/>
    public string cTime
    {
        get
        {
            return this.cTimeField;
        }
        set
        {
            this.cTimeField = value;
        }
    }
}

