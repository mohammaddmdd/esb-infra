using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.LoadAccountByAccountNumberService.Models
{
    [XmlRoot(ElementName = "topicVO")]
    public class TopicVO
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }

        [XmlElement(ElementName = "title")]
        public string Title { get; set; }

        [XmlElement(ElementName = "code")]
        public string Code { get; set; }

        [XmlElement(ElementName = "TypeCode")]
        public string TypeCode { get; set; }

        [XmlElement(ElementName = "TypeName")]
        public string TypeName { get; set; }

        [XmlElement(ElementName = "NumOfOpennableAccountsCode")]
        public string NumOfOpennableAccountsCode { get; set; }

        [XmlElement(ElementName = "NumOfOpennableAccountsName")]
        public string NumOfOpennableAccountsName { get; set; }

        [XmlElement(ElementName = "PermanentOrTemporaryCode")]
        public string PermanentOrTemporaryCode { get; set; }

        [XmlElement(ElementName = "PermanentOrTemporaryName")]
        public string PermanentOrTemporaryName { get; set; }

        [XmlElement(ElementName = "underLineOrOverLineCode")]
        public string UnderLineOrOverLineCode { get; set; }

        [XmlElement(ElementName = "underLineOrOverLineName")]
        public string UnderLineOrOverLineName { get; set; }

        [XmlElement(ElementName = "hasOppositeAccount")]
        public string HasOppositeAccount { get; set; }

        [XmlElement(ElementName = "isDebtor")]
        public string IsDebtor { get; set; }
    }

    [XmlRoot(ElementName = "branchVO")]
    public class BranchVO
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }

        [XmlElement(ElementName = "code")]
        public string Code { get; set; }

        [XmlElement(ElementName = "name")]
        public string Name { get; set; }

        [XmlElement(ElementName = "samCode")]
        public string SamCode { get; set; }

        [XmlElement(ElementName = "globalCode")]
        public string GlobalCode { get; set; }

        [XmlElement(ElementName = "bankCode")]
        public string BankCode { get; set; }

        [XmlElement(ElementName = "bankName")]
        public string BankName { get; set; }
    }

    [XmlRoot(ElementName = "currencyVO")]
    public class CurrencyVO
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }

        [XmlElement(ElementName = "centralBankCode")]
        public string CentralBankCode { get; set; }

        [XmlElement(ElementName = "name")]
        public string Name { get; set; }

        [XmlElement(ElementName = "globalCode")]
        public string GlobalCode { get; set; }

        [XmlElement(ElementName = "ForeignName")]
        public string ForeignName { get; set; }

        [XmlElement(ElementName = "swiftCode")]
        public string SwiftCode { get; set; }

        [XmlElement(ElementName = "isoCode")]
        public string IsoCode { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.LoadAccountByAccountNumberResponseVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "accountNumber")]
        public string AccountNumber { get; set; }

        [XmlElement(ElementName = "id")]
        public string Id { get; set; }

        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }

        [XmlElement(ElementName = "title")]
        public string Title { get; set; }

        [XmlElement(ElementName = "minAmount")]
        public string MinAmount { get; set; }

        [XmlElement(ElementName = "maxAmount")]
        public string MaxAmount { get; set; }

        [XmlElement(ElementName = "baseCurrencyAmount")]
        public string BaseCurrencyAmount { get; set; }

        [XmlElement(ElementName = "debtorAmount")]
        public string DebtorAmount { get; set; }

        [XmlElement(ElementName = "creditorAmount")]
        public string CreditorAmount { get; set; }

        [XmlElement(ElementName = "openingDate")]
        public string OpeningDate { get; set; }

        [XmlElement(ElementName = "lastBuildDateTime")]
        public string LastBuildDateTime { get; set; }

        [XmlElement(ElementName = "lastSettleDateTime")]
        public string LastSettleDateTime { get; set; }

        [XmlElement(ElementName = "statusName")]
        public string StatusName { get; set; }

        [XmlElement(ElementName = "statusCode")]
        public string StatusCode { get; set; }

        [XmlElement(ElementName = "topicVO")]
        public TopicVO TopicVO { get; set; }

        [XmlElement(ElementName = "branchVO")]
        public BranchVO BranchVO { get; set; }

        [XmlElement(ElementName = "currencyVO")]
        public CurrencyVO CurrencyVO { get; set; }
    }
}
