using System.Xml.Serialization;

namespace Mediator.In.Core.PersonalAccessible.Models.ResponseModels
{
    public class ResponseSharedSystemOperation
    {
        [XmlElement(ElementName = "sequenceCode")]
        public string SequenceCode { get; set; }

        [XmlElement(ElementName = "name")]
        public string Name { get; set; }

        [XmlElement(ElementName = "subSystem")]
        public string Subsystem { get; set; }
    }
}


