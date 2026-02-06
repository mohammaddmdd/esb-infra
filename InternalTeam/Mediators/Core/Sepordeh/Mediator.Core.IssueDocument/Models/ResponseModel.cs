using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using System.Xml.Serialization;

namespace Mediator.Core.IssueDocument.Models
{
    public class ResponseModel
    {
        [Description("وضعیت عملیات")]
        public int RsCode { get; set; }
        [Description("شماره پیگیری")]
        public string TransactionCode { get; set; }
        [Description("")]
        public string DocumentNumber { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class List
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO")]
        public List<TransferMoneyReturnVO> list { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO")]
    public class TransferMoneyReturnVO: GeneralVO
    {
        [XmlElement(ElementName = "depositNumber")]
        public string depositNumber { get; set; }
        [XmlElement(ElementName = "depositIBAN")]
        public string depositIBAN { get; set; }
        [XmlElement(ElementName = "currentAmount")]
        public string currentAmount { get; set; }
        [XmlElement(ElementName = "currentWithdrawableAmount")]
        public string currentWithdrawableAmount { get; set; }
        
    }
     
    //[XmlRoot("map")]
    //public class Map<TKey, TValue> : Dictionary<TKey, TValue>, IXmlSerializable
    //{
    //    public XmlSchema GetSchema()
    //    {
    //        return null;
    //    }

    //    public void ReadXml(XmlReader reader)
    //    {
    //        XmlSerializer keySerializer = new XmlSerializer(typeof(TKey));
    //        XmlSerializer valueSerializer = new XmlSerializer(typeof(TValue));
    //        bool wasEmpty = reader.IsEmptyElement;

    //        reader.Read();
    //        if (wasEmpty)
    //            return;

    //        while (reader.NodeType != XmlNodeType.EndElement)
    //        {
    //            reader.ReadStartElement("entry");
    //            TKey key = (TKey)keySerializer.Deserialize(reader);

    //            TValue value;
    //            if (reader.Name.ToLower() == "null")
    //                value = (TValue)reader.ReadElementContentAsObject();
    //            else
    //                value = (TValue)valueSerializer.Deserialize(reader);

    //            Add(key, value);
    //            reader.ReadEndElement();
    //            reader.MoveToContent();
    //        }

    //        reader.ReadEndElement();
    //    }

    //    public void WriteXml(XmlWriter writer)
    //    {
    //        XmlSerializer keySerializer = new XmlSerializer(typeof(TKey));
    //        XmlSerializer valueSerializer = new XmlSerializer(typeof(TValue));

    //        foreach (TKey key in Keys)
    //        {
    //            writer.WriteStartElement("entry");
    //            keySerializer.Serialize(writer, key);
    //            TValue value = this[key];
    //            valueSerializer.Serialize(writer, value);
    //            writer.WriteEndElement();
    //        }
    //    }
    //}
}