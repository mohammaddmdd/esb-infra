using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetDepositBalanceInfo.Models
{

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositBalanceInfoDTO")]
    public class DepositBalanceInfoDTO
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "family")]
        public string Family { get; set; }
        [XmlElement(ElementName = "nationalId")]
        public string NationalId { get; set; }
        [XmlElement(ElementName = "commercialId")]
        public string CommercialId { get; set; }
        [XmlElement(ElementName = "foreignNationalId")]
        public string ForeignNationalId { get; set; }
        [XmlElement(ElementName = "customerAddress")]
        public string CustomerAddress { get; set; }
        [XmlElement(ElementName = "customerPostalCode")]
        public string CustomerPostcode { get; set; }
        [XmlElement(ElementName = "customerMobile")]
        public string CustomerMobile { get; set; }
        [XmlElement(ElementName = "accountBalance")]
        public string AccountBalance { get; set; }
        [XmlElement(ElementName = "balanceDateTime")]
        public string BalanceDateTime { get; set; }
        [XmlElement(ElementName = "iban")]
        public string Iban { get; set; }
        [XmlElement(ElementName = "bankCode")]
        public string BankCode { get; set; }
        [XmlElement(ElementName = "bankName")]
        public string BankName { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "branchAddress")]
        public string BranchAddress { get; set; }
        [XmlElement(ElementName = "isCurrencyAccount")]
        public string IsCurrencyAccount { get; set; }
        [XmlElement(ElementName = "currencyUnit")]
        public string CurrencyUnit { get; set; }
        [XmlElement(ElementName = "currencyRate")]
        public string CurrencyRate { get; set; }
        [XmlElement(ElementName = "currencyAccountBalance")]
        public string CurrencyAccountBalance { get; set; }
        [XmlElement(ElementName = "personType")]
        public string PersonType { get; set; }
        [XmlElement(ElementName = "accountType")]
        public string AccountType { get; set; }
        [XmlElement(ElementName = "contributionPercent")]
        public string ContributionPercent { get; set; }
    }

    [XmlRoot(ElementName = "depositBalanceInfos")]
    public class DepositBalanceInfos
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositBalanceInfoDTO")]
        public List<DepositBalanceInfoDTO> DepositBalanceInfoDTO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositBalanceInfo")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "depositBalanceInfos")]
        public DepositBalanceInfos DepositBalanceInfos { get; set; }
    }
}
