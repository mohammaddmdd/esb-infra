using System.Xml.Serialization;
namespace ServiceBus.ApiGateway.BTM.ResponseModels
{
    [XmlRoot(ElementName = "depositOwnerCustomerNumberList")]
    public class DepositOwnerCustomerNumberList
    {
        [XmlElement(ElementName = "string")]
        public string String { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.ReverseOpenDepositVO")]
    public class ReverseOpenDepositVO
    {
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }
        [XmlElement(ElementName = "depositIban")]
        public string DepositIban { get; set; }
        [XmlElement(ElementName = "depositTitle")]
        public string DepositTitle { get; set; }
        [XmlElement(ElementName = "openingDate")]
        public string OpeningDate { get; set; }
        [XmlElement(ElementName = "depositTypeNumber")]
        public string DepositTypeNumber { get; set; }
        [XmlElement(ElementName = "mainCustomerNumber")]
        public string MainCustomerNumber { get; set; }
        [XmlElement(ElementName = "depositOwnerCustomerNumberList")]
        public DepositOwnerCustomerNumberList DepositOwnerCustomerNumberList { get; set; }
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
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class OpeningLongTermDepositReverseResponseModel
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.ReverseOpenDepositVO")]
        public ReverseOpenDepositVO ReverseOpenDepositVO { get; set; }
    }

}
