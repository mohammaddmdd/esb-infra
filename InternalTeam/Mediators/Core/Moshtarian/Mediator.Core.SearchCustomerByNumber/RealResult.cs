using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;

namespace Mediator.Core.SearchCustomerByNumber
{
    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true)]
    [System.Xml.Serialization.XmlRoot("com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO", Namespace = "", IsNullable = false)]
    public partial class SearchRealCustomerResultVO : GeneralVO
    {
        public SearchRealCustomerVOs searchCustomerVOs { get; set; }
    }

    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true)]
    public partial class SearchRealCustomerVOs : Person
    {
        private string _eparchyCode;
        private string _provinceCode;
        public string birthCityName { get; set; }
        public string birthCityCode { get; set; }
        public string deathStatus { get; set; }
        public string birthDate { get; set; }
        public string fatherName { get; set; }
        public string firstName { get; set; }
        public string genderType { get; set; }
        public string lastName { get; set; }
        public string nationalCode { get; set; }
        public string birthCountry { get; set; }
        public string validateCustomer { get; set; }
        public string nationality { get; set; }
        public string identificationDocumentExpirationDate { get; set; }
        public string identificationDocumentNumber { get; set; }
        public string identificationDocumentType { get; set; }
        public string identificationNumber { get; set; }
        public string address { get; set; }
        public string postCode { get; set; }
        public string approveType { get; set; }
        public string customerType { get; set; }
        public string cellphoneNumber { get; set; }
        public string requestId { get; set; }

        public string email { get; set; }
        public string addressType { get; set; }
        public string provinceCode { get => _provinceCode.ToSafeDigit(); set => _provinceCode = value; }
        public string cityName { get; set; }
        public string eparchyCode { get => _eparchyCode.ToSafeDigit(); set => _eparchyCode = value; }
        public string serialNumber { get; set; }
        public string seriNumber { get; set; }
        public string degreeType { get; set; }
        public string mariageType { get; set; }
    }
}