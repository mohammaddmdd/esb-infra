using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Assurance.SearchCustomerByNumber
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
    public partial class SearchRealCustomerVOs : GeneralVO
    {
        public string birthCityCode { get; set; }
        public string birthCityName { get; set; }
        public string birthDate { get; set; }
        public string customerId { get; set; }
        public string deathStatus { get; set; }
        public string degreeType { get; set; }
        public string fatherName { get; set; }
        public string firstName { get; set; }
        public string genderType { get; set; }
        public string identificationNumber { get; set; }
        public string lastName { get; set; }
        public string marriageType { get; set; }
        public string nationalCode { get; set; }
        public string birthCertificateSerialNumber { get; set; }
        public string validateCustomer { get; set; }
        public string address { get; set; }
        public string postCode { get; set; }
        public string cid { get; set; }
        public string approveDate { get; set; }
        public string approveType { get; set; }
        public string createBranchCode { get; set; }
        public string createDate { get; set; }
        public string createTime { get; set; }
        public string cellphoneNumber { get; set; }
        public string customerType { get; set; }
        public string shahab { get; set; }
        public string requestId { get; set; }
    }
}
