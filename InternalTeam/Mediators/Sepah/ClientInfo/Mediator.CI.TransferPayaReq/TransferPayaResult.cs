using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.CI.TransferPayaReq
{
    [Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [XmlRoot("com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO", Namespace = "", IsNullable = false)]
    public partial class ACHCreditTransferRegistrationVO : GeneralVO
    {
        public ACHCreditTransferRegistrationVOCts cts { get; set; }
    }

    [Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class ACHCreditTransferRegistrationVOCts
    {
        [XmlElement("com.fanap.business.ach.valueobjects.CTRequestReturnResult")]
        public CTRequestReturnResult CTRequestReturnResult { get; set; }
    }

    [Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class CTRequestReturnResult : GeneralVO
    {
        public ulong id { get; set; }
        public string transferMoneyBillNumber { get; set; }
        public ulong endToEndId { get; set; }
        public string registerDate { get; set; }
        public string address { get; set; }
        public long customerNumber { get; set; }
        public long postalCode { get; set; }
        public string destinationIBAN { get; set; }
        public string emailAddress { get; set; }
        public string transferDescription { get; set; }
        public ulong nationalCode { get; set; }
        public long registrantBranchCode { get; set; }
        public string dueDate { get; set; }
        public long amount { get; set; }
        public string sourceDepositNumber { get; set; }
        public string senderReturnDepositNumber { get; set; }
        public string registerTime { get; set; }
        public string receiverFullName { get; set; }
        public string fullName { get; set; }
        public string phoneNumber { get; set; }
        public string depositIBAN { get; set; }
        public long destinationBankCode { get; set; }
        public string destinationBankName { get; set; }
        public string state { get; set; }
        public object requestId { get; set; }
    }
}