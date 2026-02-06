namespace Mediator.Ex.DaneshRefah.CreditInquiryAccount.Models
{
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

        private creditInquiryAccountResponse creditInquiryAccountResponseField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "http://wsc.cm.dpi.ir/")]
        public creditInquiryAccountResponse creditInquiryAccountResponse
        {
            get
            {
                return this.creditInquiryAccountResponseField;
            }
            set
            {
                this.creditInquiryAccountResponseField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://wsc.cm.dpi.ir/")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://wsc.cm.dpi.ir/", IsNullable = false)]
    public partial class creditInquiryAccountResponse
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

        private returnSignonResponse signonResponseField;

        private string requestMessageHeaderField;

        private string responseMessageHeaderField;

        private returnCreditInquiryAccountResponseServices creditInquiryAccountResponseServicesField;

        /// <remarks/>
        public returnSignonResponse signonResponse
        {
            get
            {
                return this.signonResponseField;
            }
            set
            {
                this.signonResponseField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string requestMessageHeader
        {
            get
            {
                return this.requestMessageHeaderField;
            }
            set
            {
                this.requestMessageHeaderField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string responseMessageHeader
        {
            get
            {
                return this.responseMessageHeaderField;
            }
            set
            {
                this.responseMessageHeaderField = value;
            }
        }

        /// <remarks/>
        public returnCreditInquiryAccountResponseServices creditInquiryAccountResponseServices
        {
            get
            {
                return this.creditInquiryAccountResponseServicesField;
            }
            set
            {
                this.creditInquiryAccountResponseServicesField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class returnSignonResponse
    {

        private string transactionLocalDateTimeField;

        private returnSignonResponseStatus statusField;

        private System.DateTime serverDateField;

        private string languageField;

        private string sessionKeyField;

        private System.DateTime expirationDateField;

        private string expirationDateStringField;

        private string usernameField;

        private string authenticationMethodField;

        private string secondPasswordAuthenticationMethodField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string transactionLocalDateTime
        {
            get
            {
                return this.transactionLocalDateTimeField;
            }
            set
            {
                this.transactionLocalDateTimeField = value;
            }
        }

        /// <remarks/>
        public returnSignonResponseStatus status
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
        public System.DateTime serverDate
        {
            get
            {
                return this.serverDateField;
            }
            set
            {
                this.serverDateField = value;
            }
        }

        /// <remarks/>
        public string language
        {
            get
            {
                return this.languageField;
            }
            set
            {
                this.languageField = value;
            }
        }

        /// <remarks/>
        public string sessionKey
        {
            get
            {
                return this.sessionKeyField;
            }
            set
            {
                this.sessionKeyField = value;
            }
        }

        /// <remarks/>
        public System.DateTime expirationDate
        {
            get
            {
                return this.expirationDateField;
            }
            set
            {
                this.expirationDateField = value;
            }
        }

        /// <remarks/>
        public string expirationDateString
        {
            get
            {
                return this.expirationDateStringField;
            }
            set
            {
                this.expirationDateStringField = value;
            }
        }

        /// <remarks/>
        public string username
        {
            get
            {
                return this.usernameField;
            }
            set
            {
                this.usernameField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string authenticationMethod
        {
            get
            {
                return this.authenticationMethodField;
            }
            set
            {
                this.authenticationMethodField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string secondPasswordAuthenticationMethod
        {
            get
            {
                return this.secondPasswordAuthenticationMethodField;
            }
            set
            {
                this.secondPasswordAuthenticationMethodField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class returnSignonResponseStatus
    {

        private string statusCodeField;

        private string serverCodeField;

        private string descriptionField;

        /// <remarks/>
        public string statusCode
        {
            get
            {
                return this.statusCodeField;
            }
            set
            {
                this.statusCodeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string serverCode
        {
            get
            {
                return this.serverCodeField;
            }
            set
            {
                this.serverCodeField = value;
            }
        }

        /// <remarks/>
        public string description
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
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class returnCreditInquiryAccountResponseServices
    {

        private string requestUUIDField;

        private string transactionLocalDateTimeField;

        private returnCreditInquiryAccountResponseServicesStatus statusField;

        private returnCreditInquiryAccountResponseServicesInquiryAccountInfoResponses[] inquiryAccountInfoResponsesField;

        /// <remarks/>
        public string requestUUID
        {
            get
            {
                return this.requestUUIDField;
            }
            set
            {
                this.requestUUIDField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string transactionLocalDateTime
        {
            get
            {
                return this.transactionLocalDateTimeField;
            }
            set
            {
                this.transactionLocalDateTimeField = value;
            }
        }

        /// <remarks/>
        public returnCreditInquiryAccountResponseServicesStatus status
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
        [System.Xml.Serialization.XmlElementAttribute("inquiryAccountInfoResponses")]
        public returnCreditInquiryAccountResponseServicesInquiryAccountInfoResponses[] inquiryAccountInfoResponses
        {
            get
            {
                return this.inquiryAccountInfoResponsesField;
            }
            set
            {
                this.inquiryAccountInfoResponsesField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class returnCreditInquiryAccountResponseServicesStatus
    {

        private string statusCodeField;

        private string serverCodeField;

        private string descriptionField;

        /// <remarks/>
        public string statusCode
        {
            get
            {
                return this.statusCodeField;
            }
            set
            {
                this.statusCodeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string serverCode
        {
            get
            {
                return this.serverCodeField;
            }
            set
            {
                this.serverCodeField = value;
            }
        }

        /// <remarks/>
        public string description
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
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class returnCreditInquiryAccountResponseServicesInquiryAccountInfoResponses
    {

        private string refNumberField;

        private string receivedDateField;

        private string receivedTimeField;

        private string sendDateField;

        private string sendTimeField;

        private string accountNoField;

        private string sayahCodeField;

        private string customerIdField;

        private string nationalIdField;

        private string customerTypeField;

        private string subOrganField;

        private string shahabCodeField;

        private string accountDescriptionField;

        private string accountTypeField;

        private string accountTypeTitleField;

        private string customerAccountRelationTypeField;

        private string accountStatusField;

        private bool crdFlagField;

        private bool debFlagField;

        private string branchIdField;

        private string ibanValueField;

        private string shareField;

        private string balanceField;

        private string avalBalanceField;

        private bool isSpecialField;

        private bool hasSupporterField;

        private string firstNameField;

        private string lastNameField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string refNumber
        {
            get
            {
                return this.refNumberField;
            }
            set
            {
                this.refNumberField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string receivedDate
        {
            get
            {
                return this.receivedDateField;
            }
            set
            {
                this.receivedDateField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string receivedTime
        {
            get
            {
                return this.receivedTimeField;
            }
            set
            {
                this.receivedTimeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string sendDate
        {
            get
            {
                return this.sendDateField;
            }
            set
            {
                this.sendDateField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string sendTime
        {
            get
            {
                return this.sendTimeField;
            }
            set
            {
                this.sendTimeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string accountNo
        {
            get
            {
                return this.accountNoField;
            }
            set
            {
                this.accountNoField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string sayahCode
        {
            get
            {
                return this.sayahCodeField;
            }
            set
            {
                this.sayahCodeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string customerId
        {
            get
            {
                return this.customerIdField;
            }
            set
            {
                this.customerIdField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string nationalId
        {
            get
            {
                return this.nationalIdField;
            }
            set
            {
                this.nationalIdField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string customerType
        {
            get
            {
                return this.customerTypeField;
            }
            set
            {
                this.customerTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string subOrgan
        {
            get
            {
                return this.subOrganField;
            }
            set
            {
                this.subOrganField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string shahabCode
        {
            get
            {
                return this.shahabCodeField;
            }
            set
            {
                this.shahabCodeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string accountDescription
        {
            get
            {
                return this.accountDescriptionField;
            }
            set
            {
                this.accountDescriptionField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string accountType
        {
            get
            {
                return this.accountTypeField;
            }
            set
            {
                this.accountTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string accountTypeTitle
        {
            get
            {
                return this.accountTypeTitleField;
            }
            set
            {
                this.accountTypeTitleField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string customerAccountRelationType
        {
            get
            {
                return this.customerAccountRelationTypeField;
            }
            set
            {
                this.customerAccountRelationTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string accountStatus
        {
            get
            {
                return this.accountStatusField;
            }
            set
            {
                this.accountStatusField = value;
            }
        }

        /// <remarks/>
        public bool crdFlag
        {
            get
            {
                return this.crdFlagField;
            }
            set
            {
                this.crdFlagField = value;
            }
        }

        /// <remarks/>
        public bool debFlag
        {
            get
            {
                return this.debFlagField;
            }
            set
            {
                this.debFlagField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string branchId
        {
            get
            {
                return this.branchIdField;
            }
            set
            {
                this.branchIdField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string ibanValue
        {
            get
            {
                return this.ibanValueField;
            }
            set
            {
                this.ibanValueField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string share
        {
            get
            {
                return this.shareField;
            }
            set
            {
                this.shareField = value;
            }
        }

        /// <remarks/>
        public string balance
        {
            get
            {
                return this.balanceField;
            }
            set
            {
                this.balanceField = value;
            }
        }

        /// <remarks/>
        public string avalBalance
        {
            get
            {
                return this.avalBalanceField;
            }
            set
            {
                this.avalBalanceField = value;
            }
        }

        /// <remarks/>
        public bool isSpecial
        {
            get
            {
                return this.isSpecialField;
            }
            set
            {
                this.isSpecialField = value;
            }
        }

        /// <remarks/>
        public bool hasSupporter
        {
            get
            {
                return this.hasSupporterField;
            }
            set
            {
                this.hasSupporterField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string firstName
        {
            get
            {
                return this.firstNameField;
            }
            set
            {
                this.firstNameField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(IsNullable = true)]
        public string lastName
        {
            get
            {
                return this.lastNameField;
            }
            set
            {
                this.lastNameField = value;
            }
        }
    }
}
