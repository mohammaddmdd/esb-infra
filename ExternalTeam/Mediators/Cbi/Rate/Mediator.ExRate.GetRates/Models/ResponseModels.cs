
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "http://schemas.xmlsoap.org/soap/envelope/", IsNullable = false)]
public class Envelope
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
public class EnvelopeBody
{

    private getRatesResponse getRatesResponseField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "http://internetservice.rate.cbi/")]
    public getRatesResponse getRatesResponse
    {
        get
        {
            return this.getRatesResponseField;
        }
        set
        {
            this.getRatesResponseField = value;
        }
    }
}

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://internetservice.rate.cbi/")]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "http://internetservice.rate.cbi/", IsNullable = false)]
public class getRatesResponse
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
public class @return
{

    private bool? okField;

    private string errorField;

    private returnRates[] ratesField;

    /// <remarks/>
    public bool? OK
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
}

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public class returnRates
{
    private string alphabeticCodeField;

    private uint? buyField;

    private string coefField;

    private decimal equalityRateField;

    private string farsiNameField;

    private bool isBaseCurrencyField;

    private string isoCodeField;

    private string nameField;

    private string numericCodeField;

    private string operationField;

    private string persianDateField;

    private uint? sellField;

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
    public uint? buy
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
    public string coef
    {
        get
        {
            return this.coefField;
        }
        set
        {
            this.coefField = value;
        }
    }

    /// <remarks/>
    public decimal equalityRate
    {
        get
        {
            return this.equalityRateField;
        }
        set
        {
            this.equalityRateField = value;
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
    public bool isBaseCurrency
    {
        get
        {
            return this.isBaseCurrencyField;
        }
        set
        {
            this.isBaseCurrencyField = value;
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
    public string numericCode
    {
        get
        {
            return this.numericCodeField;
        }
        set
        {
            this.numericCodeField = value;
        }
    }

    /// <remarks/>
    public string operation
    {
        get
        {
            return this.operationField;
        }
        set
        {
            this.operationField = value;
        }
    }

    /// <remarks/>
    public string persianDate
    {
        get
        {
            return this.persianDateField;
        }
        set
        {
            this.persianDateField = value;
        }
    }

    /// <remarks/>
    public uint? sell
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
}

