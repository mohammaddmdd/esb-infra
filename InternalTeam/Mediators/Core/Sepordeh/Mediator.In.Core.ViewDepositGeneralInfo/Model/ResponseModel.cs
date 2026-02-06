using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace Mediator.In.Core.ViewDepositGeneralInfo.Model
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositGeneralInfoVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "depositTitle")]
        public string DepositTitle { get; set; }
        [XmlElement(ElementName = "depositTypeNumber")]
        public string DepositTypeNumber { get; set; }
        [XmlElement(ElementName = "isSpecial")]
        public bool IsSpecial { get; set; }
        [XmlElement(ElementName = "isLongTerm")]
        public bool IsLongTerm { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public OtherValues OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
    public partial class OtherValues
    {
        public string GetValue(string name)
        {
            return entry != null && entry.Any(b => b.@string.Length == 2 && b.@string[0] == name)
                ? entry.SingleOrDefault(b => b.@string[0] == name)?.@string[1]
                : "";
        }
        private OtherValuesEntry[] entryField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("entry")]
        public OtherValuesEntry[] entry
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
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class OtherValuesEntry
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
}
