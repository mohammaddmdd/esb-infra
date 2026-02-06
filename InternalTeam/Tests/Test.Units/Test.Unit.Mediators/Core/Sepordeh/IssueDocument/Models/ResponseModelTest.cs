using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.Xml.Serialization;

namespace Test.Unit.Mediators.Core.Sepordeh.IssueDocument.Models
{
    [XmlRoot(ElementName = "list")]
    public class ResponseModelTest
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO")]
        public List<TransferMoneyReturnVO> list { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO")]
    public class TransferMoneyReturnVO
    {
        [XmlElement(ElementName = "depositNumber")]
        public string depositNumber { get; set; }

        [XmlElement(ElementName = "depositIBAN")]
        public string depositIBAN { get; set; }

        [XmlElement(ElementName = "currentAmount")]
        public string currentAmount { get; set; }

        [XmlElement(ElementName = "currentWithdrawableAmount")]
        public string currentWithdrawableAmount { get; set; }

        [XmlElement(ElementName = "rsCode")]
        public string rsCode { get; set; }

        [XmlElement(ElementName = "transactionCode")]
        public string transactionCode { get; set; }

        [XmlElement(ElementName = "otherValues")]
        public otherValues otherValues { get; set; }

        [XmlElement(ElementName = "errorMessage")]
        public string errorMessage { get; set; }

        [XmlElement(ElementName = "responseTimeMillis")]
        public string responseTimeMillis { get; set; }

        [XmlElement(ElementName = "requestDateTime")]
        public string requestDateTime { get; set; }

        [XmlElement(ElementName = "responseDateTime")]
        public string responseDateTime { get; set; }
    }

    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [XmlRoot(Namespace = "", IsNullable = false)]
    public partial class otherValues
    {
        public string GetValue(string name)
        {
            return entry != null && entry.Any(b => b.@string.Length == 2 && b.@string[0] == name)
                ? entry.SingleOrDefault(b => b.@string[0] == name)?.@string[1]
                : "";
        }

        private otherValuesEntry[] entryField;

        [XmlElement("entry")]
        public otherValuesEntry[] entry
        {
            get
            {
                return entryField;
            }
            set
            {
                entryField = value;
            }
        }
    }

    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class otherValuesEntry
    {

        private string[] stringField;

        private object nullField;

        [XmlElement("string")]
        public string[] @string
        {
            get
            {
                return stringField;
            }
            set
            {
                stringField = value;
            }
        }

        public object @null
        {
            get
            {
                return nullField;
            }
            set
            {
                nullField = value;
            }
        }
    }
}
