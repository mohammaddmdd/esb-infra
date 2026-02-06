using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.BranchGateWebService.InquiryAccountInfo
{
    public class Customer
    {
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
        [XmlElement(ElementName = "customerId")]
        public string CustomerId { get; set; }
        [XmlElement(ElementName = "postCode")]
        public string PostCode { get; set; }
        [XmlElement(ElementName = "validateCustomer")]
        public string ValidateCustomer { get; set; }
        [XmlElement(ElementName = "addressType")]
        public string AddressType { get; set; }
        [XmlElement(ElementName = "provinceCode")]
        public string ProvinceCode { get; set; }
        [XmlElement(ElementName = "cityName")]
        public string CityName { get; set; }
        [XmlElement(ElementName = "eparchyCode")]
        public string EparchyCode { get; set; }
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
        [XmlElement(ElementName = "cellphoneNo")]
        public string CellphoneNo { get; set; }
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
}
