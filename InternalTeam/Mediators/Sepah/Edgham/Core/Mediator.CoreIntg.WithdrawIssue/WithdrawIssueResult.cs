using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Xml;
using System.Xml.Serialization;

namespace Mediator.CoreIntg.WithdrawIssue
{    
    [XmlRoot]
    public class Response
    {
        [XmlElement("com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO")]
        public TransferMoneyReturnVO TransferMoneyReturnVO { get; set; }
    }

    [XmlType("com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO")]
    public class TransferMoneyReturnVO 
    {
        public string depositNumber { get; set; }
        public string depositIBAN { get; set; }
        public string currentAmount { get; set; }
        public string currentWithdrawableAmount { get; set; }        
        public List<TransferMoneyReturnVO> innerTransferMoneyReturns { get; set; }
        public string rsCode { get; set; }
        public string transactionCode { get; set; }
        public otherValues otherValues { get; set; }
        public string errorMessage { get; set; }
        public string responseTimeMillis { get; set; }
        public string requestDateTime { get; set; }
        public string responseDateTime { get; set; }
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
}
