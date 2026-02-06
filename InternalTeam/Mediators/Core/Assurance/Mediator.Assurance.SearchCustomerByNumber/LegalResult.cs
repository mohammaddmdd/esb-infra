using System;
using System.Collections.Generic;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Assurance.SearchCustomerByNumber
{
    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true)]
    [System.Xml.Serialization.XmlRoot("com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO", Namespace = "", IsNullable = false)]
    public partial class SearchLegalCustomerResultVO : GeneralVO
    {
        public SearchLegalCustomerVOs searchCustomerVOs { get; set; }
    }

    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true)]
    public partial class SearchLegalCustomerVOs : GeneralVO
    {
        public string address { get; set; }
        public string customerId { get; set; }
        public string nameDescPe { get; set; }
        public string nationalId { get; set; }
        public string postCode { get; set; }
        public string registerDate { get; set; }
        public string registerNumber { get; set; }
        public string registerLocation { get; set; }
        public string state { get; set; }
        public string validateCustomer { get; set; }
        public string cid { get; set; }
        public string approveDate { get; set; }
        public string approveType { get; set; }
        public string createBranchCode { get; set; }
        public string createDate { get; set; }
        public string createTime { get; set; }
        public string customerType { get; set; }
        public string cellphoneNumber { get; set; }
        public string shahab { get; set; }
        public string requestId { get; set; }
    }
}
