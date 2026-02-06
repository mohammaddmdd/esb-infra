using ServiceBus.ApiGateway.Core.Business.Mediator;


namespace Test.Unit.Mediators.Core.PayaSatna.TransferPayaRequest.Models
{
    internal class ResultModel
    {
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
        [System.Xml.Serialization.XmlRootAttribute("com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO", Namespace = "", IsNullable = false)]
        public partial class ACHCreditTransferRegistrationVO : GeneralVO
        {
            public ACHCreditTransferRegistrationVOCts cts { get; set; }
        }

        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
        public partial class ACHCreditTransferRegistrationVOCts
        {

            [System.Xml.Serialization.XmlElementAttribute("com.fanap.business.ach.valueobjects.CTRequestReturnResult")]
            public CTRequestReturnResult CTRequestReturnResult { get; set; }
        }

        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
        public partial class CTRequestReturnResult : GeneralVO
        {
            public ulong id { get; set; }
            public string transferMoneyBillNumber { get; set; }
            public ulong endToEndId { get; set; }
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
            public string requestId { get; set; }
        }
    }
}