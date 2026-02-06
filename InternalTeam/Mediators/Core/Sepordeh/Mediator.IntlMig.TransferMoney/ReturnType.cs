using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Mediator.IntlMig.TransferMoney
{
  
    public class DepositIssueResult
    {
        [Description("وضعیت عملیات")]
        public int RsCode { get; set; }
        [Description("شماره پیگیری")]
        public string TransactionCode { get; set; }
        [Description("")]
        public string DocumentNumber { get; set; }
    }

    [XmlRoot]
    public class Result
    {
        [XmlArrayItem("com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO")]
        public List<TransferMoneyReturnVO> list { get; set; }
    }

    [XmlType("com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO")]
    public class TransferMoneyReturnVO : GeneralVO
    {
        public string depositNumber { get; set; }
        public string depositIBAN { get; set; }
        public string currentAmount { get; set; }
        public string currentWithdrawableAmount { get; set; }
        public List<TransferMoneyReturnVO> innerTransferMoneyReturns { get; set; }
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

    [XmlType("com.fanap.business.deposit.valueobjects.GeneralVO")]
    public class GeneralVO
    {
        public string rsCode { get; set; }
        public string transactionCode { get; set; }
        public otherValues otherValues { get; set; }
        public string errorMessage { get; set; }
        public string responseTimeMillis { get; set; }
        public string requestDateTime { get; set; }
        public string responseDateTime { get; set; }
    }

    [XmlRoot("map")]
    public class Map<TKey, TValue> : Dictionary<TKey, TValue>, IXmlSerializable
    {
        public XmlSchema GetSchema()
        {
            return null;
        }

        public void ReadXml(XmlReader reader)
        {
            XmlSerializer keySerializer = new XmlSerializer(typeof(TKey));
            XmlSerializer valueSerializer = new XmlSerializer(typeof(TValue));
            bool wasEmpty = reader.IsEmptyElement;

            reader.Read();
            if (wasEmpty)
                return;

            while (reader.NodeType != XmlNodeType.EndElement)
            {
                reader.ReadStartElement("entry");
                TKey key = (TKey)keySerializer.Deserialize(reader);

                TValue value;
                if (reader.Name.ToLower() == "null")
                    value = (TValue)reader.ReadElementContentAsObject();
                else
                    value = (TValue)valueSerializer.Deserialize(reader);

                Add(key, value);
                reader.ReadEndElement();
                reader.MoveToContent();
            }

            reader.ReadEndElement();
        }

        public void WriteXml(XmlWriter writer)
        {
            XmlSerializer keySerializer = new XmlSerializer(typeof(TKey));
            XmlSerializer valueSerializer = new XmlSerializer(typeof(TValue));

            foreach (TKey key in Keys)
            {
                writer.WriteStartElement("entry");
                keySerializer.Serialize(writer, key);
                TValue value = this[key];
                valueSerializer.Serialize(writer, value);
                writer.WriteEndElement();
            }
        }
    }

}
