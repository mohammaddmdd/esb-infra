
// NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.w3.org/2003/05/soap-envelope")]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "http://www.w3.org/2003/05/soap-envelope", IsNullable = false)]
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
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.w3.org/2003/05/soap-envelope")]
public partial class EnvelopeBody
{

    private getRatesWithCbiCodeResponse getRatesWithCbiCodeResponseField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "http://outboundservice.rateservice.mp03.saderat.cbi/")]
    public getRatesWithCbiCodeResponse getRatesWithCbiCodeResponse
    {
        get
        {
            return this.getRatesWithCbiCodeResponseField;
        }
        set
        {
            this.getRatesWithCbiCodeResponseField = value;
        }
    }
}

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://outboundservice.rateservice.mp03.saderat.cbi/")]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "http://outboundservice.rateservice.mp03.saderat.cbi/", IsNullable = false)]
public partial class getRatesWithCbiCodeResponse
{

    private @return returnField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "")]
    public @return @return
    {
        get
        {
            return this.returnField;
        }
        set
        {
            this.returnField = value;
        }
    }
}

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
public partial class @return
{

    private bool okField;

    private returnRates[] ratesField;

    private string errorField;

    /// <remarks/>
    public bool OK
    {
        get
        {
            return this.okField;
        }
        set
        {
            this.okField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("rates")]
    public returnRates[] rates
    {
        get
        {
            return this.ratesField;
        }
        set
        {
            this.ratesField = value;
        }
    }

    /// <remarks/>
    public string error
    {
        get
        {
            return this.errorField;
        }
        set
        {
            this.errorField = value;
        }
    }
}

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class returnRates
{

    private string alphabeticCodeField;

    private uint buyField;

    private string farsiNameField;

    private string isoCodeField;

    private string nameField;

    private uint sellField;

    private string cbiCodeField;

    /// <remarks/>
    public string alphabeticCode
    {
        get
        {
            return this.alphabeticCodeField;
        }
        set
        {
            this.alphabeticCodeField = value;
        }
    }

    /// <remarks/>
    public uint buy
    {
        get
        {
            return this.buyField;
        }
        set
        {
            this.buyField = value;
        }
    }

    /// <remarks/>
    public string farsiName
    {
        get
        {
            return this.farsiNameField;
        }
        set
        {
            this.farsiNameField = value;
        }
    }

    /// <remarks/>
    public string isoCode
    {
        get
        {
            return this.isoCodeField;
        }
        set
        {
            this.isoCodeField = value;
        }
    }

    /// <remarks/>
    public string name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public uint sell
    {
        get
        {
            return this.sellField;
        }
        set
        {
            this.sellField = value;
        }
    }

    /// <remarks/>
    public string cbiCode
    {
        get
        {
            return this.cbiCodeField;
        }
        set
        {
            this.cbiCodeField = value;
        }
    }
}

