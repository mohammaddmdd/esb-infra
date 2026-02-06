using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetAllUseTypes.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.uivo.KeyValueVO")]
    public class KeyValueVO
    {
        [XmlElement(ElementName = "key")]
        public string Key { get; set; }
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class List
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.uivo.KeyValueVO")]
        public List<KeyValueVO> KeyValueVO { get; set; }
    }

    [XmlRoot(ElementName = "entry")]
    public class Entry
    {
        [XmlElement(ElementName = "string")]
        public string String { get; set; }
        [XmlElement(ElementName = "list")]
        public List List { get; set; }
    }

    [XmlRoot(ElementName = "useTypes")]
    public class UseTypes
    {
        [XmlElement(ElementName = "entry")]
        public List<Entry> Entry { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.samat.UseTypeVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "useTypes")]
        public UseTypes UseTypes { get; set; }
    }
}
