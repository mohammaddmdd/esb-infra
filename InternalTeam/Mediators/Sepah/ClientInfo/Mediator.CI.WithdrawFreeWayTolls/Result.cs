using System;
using System.Xml.Serialization;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.CI.WithdrawFreeWayTolls
{

    [Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [XmlRoot("com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO", Namespace = "", IsNullable = false)]
    public partial class ACHCreditTransferRegistrationVO : GeneralVO
    {
        public ACHCreditTransferRegistrationVOCts cts { get; set; }
        [XmlText()]
        public string[] Text { get; set; }
    }

    [Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class ACHCreditTransferRegistrationVOCts
    {
        [XmlElement("com.fanap.business.ach.valueobjects.CTRequestReturnResult")]
        public CTRequestReturnResult CTRequestReturnResult { get; set; }

        [XmlText()]
        public string[] Text { get; set; }
    }

    [Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class CTRequestReturnResult : GeneralVO
    {
        public string id { get; set; }
        public string transferMoneyBillNumber { get; set; }
        public string endToEndId { get; set; }
        public string registerDate { get; set; }
        public string address { get; set; }
        public string customerNumber { get; set; }
        public string postalCode { get; set; }
        public string destinationIBAN { get; set; }
        public string emailAddress { get; set; }
        public string transferDescription { get; set; }
        public string nationalCode { get; set; }
        public string registrantBranchCode { get; set; }
        public string dueDate { get; set; }
        public string amount { get; set; }
        public string sourceDepositNumber { get; set; }
        public string senderReturnDepositNumber { get; set; }
        public string registerTime { get; set; }
        public string receiverFullName { get; set; }
        public string fullName { get; set; }
        public string phoneNumber { get; set; }
        public string depositIBAN { get; set; }
        public string destinationBankCode { get; set; }
        public string destinationBankName { get; set; }
        public string state { get; set; }
        public object requestId { get; set; }
        [XmlText()]
        public string[] Text { get; set; }
    }
}