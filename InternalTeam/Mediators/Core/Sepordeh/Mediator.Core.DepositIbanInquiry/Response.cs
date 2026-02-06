using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Mediator.Core.DepositIbanInquiry
{
    [Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [XmlRoot("com.fanap.business.deposit.service.valueobjects.ibanInquiry.Message04ServiceReturnVO", Namespace = "", IsNullable = false)]
    public partial class Response : GeneralVO
    {
        public long paymentCode { get; set; }
        public string paymentCodeValid { get; set; }
        public string referenceNumber { get; set; }
        public string requestedIban { get; set; }
        public string accountNumber { get; set; }
        public long accountStatus { get; set; }
        public long paymentID { get; set; }
        public string paymentIDValid { get; set; }
        public string accountComment { get; set; }
        public string errorCode { get; set; }
        public InquirReturnVOAccountOwner accountOwner { get; set; }
    }

    [Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class InquirReturnVOAccountOwner
    {
        [XmlElement("com.fanap.business.deposit.ibanInquiry.AccountOwnerVO")]
        public InquiryAccountOwnerVO InquiryAccountOwnerVO { get; set; }
    }

    [Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class InquiryAccountOwnerVO
    {
        public string firstName { get; set; }
        public string lastName { get; set; }
    }
}
