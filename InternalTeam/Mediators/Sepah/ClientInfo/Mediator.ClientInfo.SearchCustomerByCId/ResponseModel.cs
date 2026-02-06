using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.ClientInfo.SearchCustomerByCId
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchCustomerAddressVO")]
    public class SearchCustomerAddressVO
    {
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
        [XmlElement(ElementName = "cellphoneNo")]
        public string CellphoneNo { get; set; }
        [XmlElement(ElementName = "postalCode")]
        public string PostalCode { get; set; }
        [XmlElement(ElementName = "phoneNo")]
        public string PhoneNo { get; set; }
    }

    [XmlRoot(ElementName = "searchCustomerAddressVOs")]
    public class SearchCustomerAddressVOs
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.SearchCustomerAddressVO")]
        public List<SearchCustomerAddressVO> SearchCustomerAddressVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchCustomerJobVo")]
    public class SearchCustomerJobVo
    {
        [XmlElement(ElementName = "type")]
        public string Type { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
    }

    [XmlRoot(ElementName = "searchCustomerJobVos")]
    public class SearchCustomerJobVos
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.SearchCustomerJobVo")]
        public List<SearchCustomerJobVo> SearchCustomerJobVo { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchEsbRealCustomerVO")]
    public class SearchRealCustomerVO
    {
        [XmlElement(ElementName = "birthCityCode")]
        public string BirthCityCode { get; set; }
        [XmlElement(ElementName = "birthCityName")]
        public string BirthCityName { get; set; }
        [XmlElement(ElementName = "birthDate")]
        public string BirthDate { get; set; }
        [XmlElement(ElementName = "customerId")]
        public string CustomerId { get; set; }
        [XmlElement(ElementName = "deathStatus")]
        public string DeathStatus { get; set; }
        [XmlElement(ElementName = "degreeType")]
        public string DegreeType { get; set; }
        [XmlElement(ElementName = "fatherName")]
        public string FatherName { get; set; }
        [XmlElement(ElementName = "firstName")]
        public string FirstName { get; set; }
        [XmlElement(ElementName = "genderType")]
        public string GenderType { get; set; }
        [XmlElement(ElementName = "identificationNumber")]
        public string IdentificationNumber { get; set; }
        [XmlElement(ElementName = "lastName")]
        public string LastName { get; set; }
        [XmlElement(ElementName = "marriageType")]
        public string MarriageType { get; set; }
        [XmlElement(ElementName = "nationalCode")]
        public string NationalCode { get; set; }
        [XmlElement(ElementName = "birthCertificateSerialNumber")]
        public string BirthCertificateSerialNumber { get; set; }
        [XmlElement(ElementName = "validateCustomer")]
        public string ValidateCustomer { get; set; }
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
        [XmlElement(ElementName = "postCode")]
        public string PostCode { get; set; }
        [XmlElement(ElementName = "addressType")]
        public string AddressType { get; set; }
        [XmlElement(ElementName = "provinceCode")]
        public string ProvinceCode { get; set; }
        [XmlElement(ElementName = "cityName")]
        public string CityName { get; set; }
        [XmlElement(ElementName = "eparchyCode")]
        public string EparchyCode { get; set; }
        [XmlElement(ElementName = "serialNumber")]
        public string SerialNumber { get; set; }
        [XmlElement(ElementName = "seriNumber")]
        public string SeriNumber { get; set; }
        [XmlElement(ElementName = "cid")]
        public string Cid { get; set; }
        [XmlElement(ElementName = "approveDate")]
        public string ApproveDate { get; set; }
        [XmlElement(ElementName = "approveType")]
        public string ApproveType { get; set; }
        [XmlElement(ElementName = "createBranchCode")]
        public string CreateBranchCode { get; set; }
        [XmlElement(ElementName = "createDate")]
        public string CreateDate { get; set; }
        [XmlElement(ElementName = "createTime")]
        public string CreateTime { get; set; }
        [XmlElement(ElementName = "customerType")]
        public string CustomerType { get; set; }
        [XmlElement(ElementName = "cellphoneNumber")]
        public string CellphoneNumber { get; set; }
        [XmlElement(ElementName = "shahab")]
        public string Shahab { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public string OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestId")]
        public string RequestId { get; set; }
    }

    [XmlRoot(ElementName = "searchCustomerVOs")]
    public class SearchCustomerVOs
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.SearchEsbRealCustomerVO")]
        public SearchRealCustomerVO SearchRealCustomerVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchCustomerResultVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "searchCustomerVOs")]
        public SearchCustomerVOs SearchCustomerVOs { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public otherValues otherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }

    // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
    public partial class otherValues
    {
        public string GetValue(string name)
        {
            return entry != null && entry.Any(b => b.@string.Length == 2 && b.@string[0] == name)
                ? entry.SingleOrDefault(b => b.@string[0] == name)?.@string[1]
                : "";
        }
        private otherValuesEntry[] entryField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("entry")]
        public otherValuesEntry[] entry
        {
            get
            {
                return this.entryField;
            }
            set
            {
                this.entryField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class otherValuesEntry
    {

        private string[] stringField;

        private object nullField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("string")]
        public string[] @string
        {
            get
            {
                return this.stringField;
            }
            set
            {
                this.stringField = value;
            }
        }

        /// <remarks/>
        public object @null
        {
            get
            {
                return this.nullField;
            }
            set
            {
                this.nullField = value;
            }
        }
    }

}
