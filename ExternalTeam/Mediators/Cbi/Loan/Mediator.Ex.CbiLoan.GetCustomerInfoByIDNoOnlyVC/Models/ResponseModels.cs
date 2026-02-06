namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoOnlyVC.Models;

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

    private GetCustomerInfoByIDNoOnlyVCResponse getCustomerInfoByIDNoOnlyVCResponseField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "http://tempuri.org/")]
    public GetCustomerInfoByIDNoOnlyVCResponse GetCustomerInfoByIDNoOnlyVCResponse
    {
        get
        {
            return this.getCustomerInfoByIDNoOnlyVCResponseField;
        }
        set
        {
            this.getCustomerInfoByIDNoOnlyVCResponseField = value;
        }
    }
}

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://tempuri.org/")]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "http://tempuri.org/", IsNullable = false)]
public partial class GetCustomerInfoByIDNoOnlyVCResponse
{

    private GetCustomerInfoByIDNoOnlyVCResponseGetCustomerInfoByIDNoOnlyVCResult getCustomerInfoByIDNoOnlyVCResultField;

    /// <remarks/>
    public GetCustomerInfoByIDNoOnlyVCResponseGetCustomerInfoByIDNoOnlyVCResult GetCustomerInfoByIDNoOnlyVCResult
    {
        get
        {
            return this.getCustomerInfoByIDNoOnlyVCResultField;
        }
        set
        {
            this.getCustomerInfoByIDNoOnlyVCResultField = value;
        }
    }
}

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://tempuri.org/")]
public partial class GetCustomerInfoByIDNoOnlyVCResponseGetCustomerInfoByIDNoOnlyVCResult
{

    private CustomerInfoVC[] customerInfoVCField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
    public CustomerInfoVC[] CustomerInfoVC
    {
        get
        {
            return this.customerInfoVCField;
        }
        set
        {
            this.customerInfoVCField = value;
        }
    }
}

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "http://schemas.datacontract.org/2004/07/VEServices", IsNullable = false)]
public partial class CustomerInfoVC
{

    private string amountField;

    private string bnkCDField;

    private string bnkNameField;

    private string cBrCityCDField;

    private string cBrDTField;

    private string cBrLocField;

    private string cBrLocFertRateField;

    private string cBrNoField;

    private string cBrStateCDField;

    private string cFNameField;

    private string cGenderField;

    private string cIDNoField;

    private string cLNameField;

    private string childNoField;

    private string cityCDField;

    private string cityNameField;

    private string descriptionField;

    private string docCompleteDTField;

    private string errorMsgField;

    private string ghrDTField;

    private string hezanatField;

    private string mobileNoField;

    private string modifyDTField;

    private string pBrCityCDField;

    private string pBrDTField;

    private string pBrLocField;

    private string pBrLocFertRateField;

    private string pBrNoField;

    private string pBrStateCDField;

    private string pFNameField;

    private string pFatherField;

    private string cFatherField;

    private string pIDNoField;

    private string pLNameField;

    private string regionCDField;

    private string rejectsField;

    private string reqIDField;

    private string shbCDField;

    private string shbDateField;

    private string shbReceptionDTField;

    private string stateCDField;

    private string stateNameField;

    private string statusField;

    private string suggShbField;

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
    public string CBrCityCD
    {
        get
        {
            return this.cBrCityCDField;
        }
        set
        {
            this.cBrCityCDField = value;
        }
    }

    /// <remarks/>
    public string CBrDT
    {
        get
        {
            return this.cBrDTField;
        }
        set
        {
            this.cBrDTField = value;
        }
    }

    /// <remarks/>
    public string CBrLoc
    {
        get
        {
            return this.cBrLocField;
        }
        set
        {
            this.cBrLocField = value;
        }
    }

    /// <remarks/>
    public string CBrLocFertRate
    {
        get
        {
            return this.cBrLocFertRateField;
        }
        set
        {
            this.cBrLocFertRateField = value;
        }
    }

    /// <remarks/>
    public string CBrNo
    {
        get
        {
            return this.cBrNoField;
        }
        set
        {
            this.cBrNoField = value;
        }
    }

    /// <remarks/>
    public string CBrStateCD
    {
        get
        {
            return this.cBrStateCDField;
        }
        set
        {
            this.cBrStateCDField = value;
        }
    }

    /// <remarks/>
    public string CFName
    {
        get
        {
            return this.cFNameField;
        }
        set
        {
            this.cFNameField = value;
        }
    }

    /// <remarks/>
    public string CGender
    {
        get
        {
            return this.cGenderField;
        }
        set
        {
            this.cGenderField = value;
        }
    }

    /// <remarks/>
    public string CIDNo
    {
        get
        {
            return this.cIDNoField;
        }
        set
        {
            this.cIDNoField = value;
        }
    }

    /// <remarks/>
    public string CLName
    {
        get
        {
            return this.cLNameField;
        }
        set
        {
            this.cLNameField = value;
        }
    }

    /// <remarks/>
    public string ChildNo
    {
        get
        {
            return this.childNoField;
        }
        set
        {
            this.childNoField = value;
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
    public string DocCompleteDT
    {
        get
        {
            return this.docCompleteDTField;
        }
        set
        {
            this.docCompleteDTField = value;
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
    public string Hezanat
    {
        get
        {
            return this.hezanatField;
        }
        set
        {
            this.hezanatField = value;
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
    public string PBrCityCD
    {
        get
        {
            return this.pBrCityCDField;
        }
        set
        {
            this.pBrCityCDField = value;
        }
    }

    /// <remarks/>
    public string PBrDT
    {
        get
        {
            return this.pBrDTField;
        }
        set
        {
            this.pBrDTField = value;
        }
    }

    /// <remarks/>
    public string PBrLoc
    {
        get
        {
            return this.pBrLocField;
        }
        set
        {
            this.pBrLocField = value;
        }
    }

    /// <remarks/>
    public string PBrLocFertRate
    {
        get
        {
            return this.pBrLocFertRateField;
        }
        set
        {
            this.pBrLocFertRateField = value;
        }
    }

    /// <remarks/>
    public string PBrNo
    {
        get
        {
            return this.pBrNoField;
        }
        set
        {
            this.pBrNoField = value;
        }
    }

    /// <remarks/>
    public string PBrStateCD
    {
        get
        {
            return this.pBrStateCDField;
        }
        set
        {
            this.pBrStateCDField = value;
        }
    }

    /// <remarks/>
    public string PFName
    {
        get
        {
            return this.pFNameField;
        }
        set
        {
            this.pFNameField = value;
        }
    }

    /// <remarks/>
    public string PFather
    {
        get
        {
            return this.pFatherField;
        }
        set
        {
            this.pFatherField = value;
        }
    }

    /// <remarks/>
    public string CFather
    {
        get
        {
            return this.cFatherField;
        }
        set
        {
            this.cFatherField = value;
        }
    }

    /// <remarks/>
    public string PIDNo
    {
        get
        {
            return this.pIDNoField;
        }
        set
        {
            this.pIDNoField = value;
        }
    }

    /// <remarks/>
    public string PLName
    {
        get
        {
            return this.pLNameField;
        }
        set
        {
            this.pLNameField = value;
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

