namespace Mediator.Sayad.GetChequeBookStatusByInquiryCode
{

    // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.w3.org/2003/05/soap-envelope")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://www.w3.org/2003/05/soap-envelope", IsNullable = false)]
    public partial class Envelope
    {

        private EnvelopeHeader headerField;

        private EnvelopeBody bodyField;

        /// <remarks/>
        public EnvelopeHeader Header
        {

            get => this.headerField;
            set => this.headerField = value;
        }

        /// <remarks/>
        public EnvelopeBody Body
        {
            get => this.bodyField;
            set => this.bodyField = value;
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.w3.org/2003/05/soap-envelope")]
    public partial class EnvelopeHeader
    {

        private Signature signatureField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "http://schemas.xmlsoap.org/soap/security/2000-12")]
        public Signature Signature
        {
            get => this.signatureField;
            set => this.signatureField = value;
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/security/2000-12")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://schemas.xmlsoap.org/soap/security/2000-12", IsNullable = false)]
    public partial class Signature
    {

        private Signature1 signature1Field;

        private int mustUnderstandField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Signature", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public Signature1 Signature1
        {
            get => this.signature1Field;
            set => this.signature1Field = value;
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int MustUnderstand
        {
            get => this.mustUnderstandField;
            set => this.mustUnderstandField = value;
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.w3.org/2000/09/xmldsig#")]
    [System.Xml.Serialization.XmlRootAttribute("Signature", Namespace = "http://www.w3.org/2000/09/xmldsig#", IsNullable = false)]
    public partial class Signature1
    {

        private SignatureSignedInfo signedInfoField;

        private string signatureValueField;

        private SignatureKeyInfo keyInfoField;

        /// <remarks/>
        public SignatureSignedInfo SignedInfo
        {
            get => this.signedInfoField;
            set => this.signedInfoField = value;
        }

        /// <remarks/>
        public string SignatureValue
        {
            get => this.signatureValueField;
            set => this.signatureValueField = value;
        }

        /// <remarks/>
        public SignatureKeyInfo KeyInfo
        {
            get => this.keyInfoField;
            set => this.keyInfoField = value;
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.w3.org/2000/09/xmldsig#")]
    public partial class SignatureSignedInfo
    {

        private SignatureSignedInfoCanonicalizationMethod canonicalizationMethodField;

        private SignatureSignedInfoSignatureMethod signatureMethodField;

        private SignatureSignedInfoReference referenceField;

        /// <remarks/>
        public SignatureSignedInfoCanonicalizationMethod CanonicalizationMethod
        {
            get => this.canonicalizationMethodField;
            set => this.canonicalizationMethodField = value;
        }

        /// <remarks/>
        public SignatureSignedInfoSignatureMethod SignatureMethod
        {
            get => this.signatureMethodField;
            set => this.signatureMethodField = value;
        }

        /// <remarks/>
        public SignatureSignedInfoReference Reference
        {
            get => this.referenceField;
            set => this.referenceField = value;
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.w3.org/2000/09/xmldsig#")]
    public partial class SignatureSignedInfoCanonicalizationMethod
    {

        private string algorithmField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string Algorithm
        {
            get => this.algorithmField;
            set => this.algorithmField = value;
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.w3.org/2000/09/xmldsig#")]
    public partial class SignatureSignedInfoSignatureMethod
    {

        private string algorithmField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string Algorithm
        {
            get => this.algorithmField;
            set => this.algorithmField = value;
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.w3.org/2000/09/xmldsig#")]
    public partial class SignatureSignedInfoReference
    {

        private SignatureSignedInfoReferenceTransforms transformsField;

        private SignatureSignedInfoReferenceDigestMethod digestMethodField;

        private string digestValueField;

        private string uRIField;

        /// <remarks/>
        public SignatureSignedInfoReferenceTransforms Transforms
        {
            get => this.transformsField;
            set => this.transformsField = value;
        }

        /// <remarks/>
        public SignatureSignedInfoReferenceDigestMethod DigestMethod
        {
            get => this.digestMethodField;
            set => this.digestMethodField = value;
        }

        /// <remarks/>
        public string DigestValue
        {
            get => this.digestValueField;
            set => this.digestValueField = value;
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string URI
        {
            get => this.uRIField;
            set => this.uRIField = value;
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.w3.org/2000/09/xmldsig#")]
    public partial class SignatureSignedInfoReferenceTransforms
    {

        private SignatureSignedInfoReferenceTransformsTransform transformField;

        /// <remarks/>
        public SignatureSignedInfoReferenceTransformsTransform Transform
        {
            get => this.transformField;
            set => this.transformField = value;
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.w3.org/2000/09/xmldsig#")]
    public partial class SignatureSignedInfoReferenceTransformsTransform
    {

        private string algorithmField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string Algorithm
        {
            get => this.algorithmField;
            set => this.algorithmField = value;
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.w3.org/2000/09/xmldsig#")]
    public partial class SignatureSignedInfoReferenceDigestMethod
    {

        private string algorithmField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string Algorithm
        {
            get => this.algorithmField;
            set => this.algorithmField = value;
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.w3.org/2000/09/xmldsig#")]
    public partial class SignatureKeyInfo
    {

        private SignatureKeyInfoX509Data x509DataField;

        /// <remarks/>
        public SignatureKeyInfoX509Data X509Data
        {
            get => this.x509DataField;
            set => this.x509DataField = value;
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.w3.org/2000/09/xmldsig#")]
    public partial class SignatureKeyInfoX509Data
    {

        private string x509CertificateField;

        /// <remarks/>
        public string X509Certificate
        {
            get => this.x509CertificateField;
            set => this.x509CertificateField = value;
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.w3.org/2003/05/soap-envelope")]
    public partial class EnvelopeBody
    {

        private GetChequeBookStatusByInquiryCodeResponse getChequeBookStatusByInquiryCodeResponseField;

        private string idField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "http://tempuri.org/")]
        public GetChequeBookStatusByInquiryCodeResponse GetChequeBookStatusByInquiryCodeResponse
        {
            get => this.getChequeBookStatusByInquiryCodeResponseField;
            set => this.getChequeBookStatusByInquiryCodeResponseField = value;
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string id
        {
            get => this.idField;
            set => this.idField = value;
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://tempuri.org/")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://tempuri.org/", IsNullable = false)]
    public partial class GetChequeBookStatusByInquiryCodeResponse
    {

        private GetChequeBookStatusByInquiryCodeResponseGetChequeBookStatusByInquiryCodeResult getChequeBookStatusByInquiryCodeResultField;

        /// <remarks/>
        public GetChequeBookStatusByInquiryCodeResponseGetChequeBookStatusByInquiryCodeResult GetChequeBookStatusByInquiryCodeResult
        {
            get => this.getChequeBookStatusByInquiryCodeResultField;
            set => this.getChequeBookStatusByInquiryCodeResultField = value;
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://tempuri.org/")]
    public partial class GetChequeBookStatusByInquiryCodeResponseGetChequeBookStatusByInquiryCodeResult
    {

        private string iBANField;
        private string accountNumberField;

        private int statusCodeField;

        private string statusNameField;

        private string statusDescriptionField;

        private GetChequeBookStatusByInquiryCodeResponseGetChequeBookStatusByInquiryCodeResultChequeSerialDTO[] lstChequeSerialField;

        private int errorCodeField;

        private string errorDescriptionField;

        private string statusReasonCodeField;

        private int printeryStatusField;

        private int reserve1Field;

        /// <remarks/>
        public string AccountNumber
        {
            get => this.accountNumberField;
            set => this.accountNumberField = value;
        }
        /// <remarks/>
        public string IBAN
        {
            get => this.iBANField;
            set => this.iBANField = value;
        }
        /// <remarks/>
        public int StatusCode
        {
            get => this.statusCodeField;
            set => this.statusCodeField = value;
        }

        /// <remarks/>
        public string StatusName
        {
            get => this.statusNameField;
            set => this.statusNameField = value;
        }

        /// <remarks/>
        public string StatusDescription
        {
            get => this.statusDescriptionField;
            set => this.statusDescriptionField = value;
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("ChequeSerialDTO", IsNullable = false)]
        public GetChequeBookStatusByInquiryCodeResponseGetChequeBookStatusByInquiryCodeResultChequeSerialDTO[] LstChequeSerial
        {
            get => this.lstChequeSerialField;
            set => this.lstChequeSerialField = value;
        }

        /// <remarks/>
        public int ErrorCode
        {
            get => this.errorCodeField;
            set => this.errorCodeField = value;
        }

        /// <remarks/>
        public string ErrorDescription
        {
            get => this.errorDescriptionField;
            set => this.errorDescriptionField = value;
        }

        /// <remarks/>
        public string StatusReasonCode
        {
            get => this.statusReasonCodeField;
            set => this.statusReasonCodeField = value;
        }

        /// <remarks/>
        public int PrinteryStatus
        {
            get => this.printeryStatusField;
            set => this.printeryStatusField = value;
        }

        /// <remarks/>
        public int Reserve1
        {
            get => this.reserve1Field;
            set => this.reserve1Field = value;
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://tempuri.org/")]
    public partial class GetChequeBookStatusByInquiryCodeResponseGetChequeBookStatusByInquiryCodeResultChequeSerialDTO
    {

        private string serialNoField;

        private string chequeSerialField;

        private string issuanceDateField;

        private string expireDateField;

        private double? reserve1Field;

        private string reserve2Field;

        /// <remarks/>
        public string SerialNo
        {
            get => this.serialNoField;
            set => this.serialNoField = value;
        }

        /// <remarks/>
        public string ChequeSerial
        {
            get => this.chequeSerialField;
            set => this.chequeSerialField = value;
        }

        /// <remarks/>
        public string IssuanceDate
        {
            get => this.issuanceDateField;
            set => this.issuanceDateField = value;
        }

        /// <remarks/>
        public string ExpireDate
        {
            get => this.expireDateField;
            set => this.expireDateField = value;
        }

        /// <remarks/>
        public double? Reserve1
        {
            get => this.reserve1Field;
            set => this.reserve1Field = value;
        }

        /// <remarks/>
        public string Reserve2
        {
            get => this.reserve2Field;
            set => this.reserve2Field = value;
        }
    }
}