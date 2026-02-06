using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.SearchAssurance
{


    // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute("com.fanap.business.loan.valueobjects.SearchAssuranceVO", Namespace = "", IsNullable = false)]
    public partial class SearchAssuranceVO : GeneralVO
    {

        private comfanapbusinessloanvalueobjectsSearchAssuranceVOAssuranceVOs assuranceVOsField;

        /// <remarks/>
        public comfanapbusinessloanvalueobjectsSearchAssuranceVOAssuranceVOs assuranceVOs
        {
            get
            {
                return this.assuranceVOsField;
            }
            set
            {
                this.assuranceVOsField = value;
            }
        }

    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class comfanapbusinessloanvalueobjectsSearchAssuranceVOAssuranceVOs
    {

        private comfanapbusinessloanvalueobjectsSearchAssuranceVOAssuranceVOsComfanapbusinessloanvalueobjectsAssuranceVO AssuranceVOField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("com.fanap.business.loan.valueobjects.AssuranceVO")]
        public comfanapbusinessloanvalueobjectsSearchAssuranceVOAssuranceVOsComfanapbusinessloanvalueobjectsAssuranceVO AssuranceVO
        {
            get
            {
                return this.AssuranceVOField;
            }
            set
            {
                this.AssuranceVOField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class comfanapbusinessloanvalueobjectsSearchAssuranceVOAssuranceVOsComfanapbusinessloanvalueobjectsAssuranceVO
    {

        private long assurancePriceField;

        private string mortgageDurationField;

        private string createDateField;

        private string expireDateField;

        private long stateCodeField;

        private string cityCodeField;

        private string addressField;

        private long postalCodeField;
        private string nationalityCodeField;
        private string customerTitleField;
        private string customerNumberField;
        private string assuranceTypeCodeField;
        private string assuranceTypeNameField;
        private string RemainingPriceField;
        private string fileNumbersField;
        private bool isLoanSubjectField;

        /// <remarks/>
        public long assurancePrice
        {
            get
            {
                return this.assurancePriceField;
            }
            set
            {
                this.assurancePriceField = value;
            }
        }

        /// <remarks/>
        public string mortgageDuration
        {
            get
            {
                return this.mortgageDurationField;
            }
            set
            {
                this.mortgageDurationField = value;
            }
        }

        /// <remarks/>
        public string createDate
        {
            get
            {
                return this.createDateField;
            }
            set
            {
                this.createDateField = value;
            }
        }

        /// <remarks/>
        public string expireDate
        {
            get
            {
                return this.expireDateField;
            }
            set
            {
                this.expireDateField = value;
            }
        }

        /// <remarks/>
        public long stateCode
        {
            get
            {
                return this.stateCodeField;
            }
            set
            {
                this.stateCodeField = value;
            }
        }

        /// <remarks/>
        public string cityCode
        {
            get
            {
                return this.cityCodeField;
            }
            set
            {
                this.cityCodeField = value;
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
        public long postalCode
        {
            get
            {
                return this.postalCodeField;
            }
            set
            {
                this.postalCodeField = value;
            }
        }

        /// <remarks/>
        public string nationalityCode
        {
            get
            {
                return this.nationalityCodeField;
            }
            set
            {
                this.nationalityCodeField = value;
            }
        }

        /// <remarks/>
        public string customerTitle
        {
            get
            {
                return this.customerTitleField;
            }
            set
            {
                this.customerTitleField = value;
            }
        }

        /// <remarks/>
        public string customerNumber
        {
            get
            {
                return this.customerNumberField;
            }
            set
            {
                this.customerNumberField = value;
            }
        }

        /// <remarks/>
        public string assuranceTypeCode
        {
            get
            {
                return this.assuranceTypeCodeField;
            }
            set
            {
                this.assuranceTypeCodeField = value;
            }
        }

        /// <remarks/>
        public string assuranceTypeName
        {
            get
            {
                return this.assuranceTypeNameField;
            }
            set
            {
                this.assuranceTypeNameField = value;
            }
        }

        /// <remarks/>
        public string remainingPrice
        {
            get
            {
                return this.RemainingPriceField;
            }
            set
            {
                this.RemainingPriceField = value;
            }
        }

        /// <remarks/>
        public string fileNumber
        {
            get
            {
                return this.fileNumbersField;
            }
            set
            {
                this.fileNumbersField = value;
            }
        }

        /// <remarks/>
        public bool isLoanSubject
        {
            get
            {
                return this.isLoanSubjectField;
            }
            set
            {
                this.isLoanSubjectField = value;
            }
        }


    }



}
