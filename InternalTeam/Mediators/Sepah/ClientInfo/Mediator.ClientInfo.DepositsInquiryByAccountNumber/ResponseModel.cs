using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.ClientInfo.DepositsInquiryByAccountNumber
{
  
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.ViewDepositTransactionsInfoVO")]
    public class ViewDepositTransactionsInfoVO
    {
        [XmlElement(ElementName = "accountNumber")]
        public string AccountNumber { get; set; }
        [XmlElement(ElementName = "balanceAmount")]
        public string BalanceAmount { get; set; }
        [XmlElement(ElementName = "bes")]
        public string Bes { get; set; }
        [XmlElement(ElementName = "bed")]
        public string Bed { get; set; }
        [XmlElement(ElementName = "transactionDate")]
        public string TransactionDate { get; set; }
        [XmlElement(ElementName = "transactionTime")]
        public string TransactionTime { get; set; }
        [XmlElement(ElementName = "transactionDescriptionCode")]
        public string TransactionDescriptionCode { get; set; }
        [XmlElement(ElementName = "sideNationalCode")]
        public string SideNationalCode { get; set; }
        [XmlElement(ElementName = "docNumber")]
        public string DocNumber { get; set; }
        [XmlElement(ElementName = "operatorCode")]
        public string OperatorCode { get; set; }
        [XmlElement(ElementName = "specialNumber")]
        public string SpecialNumber { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public otherValues OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }

    // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
    public partial class otherValues
    {
        public string GetValue(string name)
        {
            return entry != null && entry.Any(b => b.@string.Length == 2 && b.@string[0] == name)
                ? entry.SingleOrDefault(b => b.@string[0] == name)?.@string[1]
                : "";
        }
        private otherValuesEntry[] entryField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("entry")]
        public otherValuesEntry[] entry
        {
            get
            {
                return this.entryField;
            }
            set
            {
                this.entryField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class otherValuesEntry
    {

        private string[] stringField;

        private object nullField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("string")]
        public string[] @string
        {
            get
            {
                return this.stringField;
            }
            set
            {
                this.stringField = value;
            }
        }

        /// <remarks/>
        public object @null
        {
            get
            {
                return this.nullField;
            }
            set
            {
                this.nullField = value;
            }
        }
    }

    [XmlRoot(ElementName = "list")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.ViewDepositTransactionsInfoVO")]
        public List<ViewDepositTransactionsInfoVO> DepositTransactionsInfoVOs { get; set; }
    }


    [XmlRoot(ElementName = "list")]
    public class GeneralVOList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.ViewDepositTransactionsInfoVO")]
        public GeneralVO DepositTransactionsInfoVO { get; set; }
    }

    public static class DictionaryGetValue
    {
        public static TValue GetValue<TKey, TValue>(this IDictionary<TKey, TValue> dict, TKey key, TValue defaultValue = default(TValue))
        {
            TValue value;
            return dict.TryGetValue(key, out value) ? value : defaultValue;
        }
    }

}
