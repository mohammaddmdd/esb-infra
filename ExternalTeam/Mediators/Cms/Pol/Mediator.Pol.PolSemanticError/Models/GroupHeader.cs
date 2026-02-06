using System.Collections.Generic;
using System.Xml.Serialization;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Pol.PolSemanticError.Models
{
    [XmlRoot(ElementName = "GrpHdr")]
    public class GroupHeader
    {
        [XmlElement(ElementName = "MsgId")]
        public string MessageIdentification { get; set; }

        [XmlElement(ElementName = "CreDtTm")]
        public string CreationDateTime { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("messageIdentification", MessageIdentification);
            dictionary.Add("creationDateTime", CreationDateTime);
        }

        //internal void ValidateRequest()
        //{
        //    if (string.IsNullOrWhiteSpace(MessageIdentification))
        //        throw new MediatorException("InvalidData GrpHdr_MsgId Null.", 1038);
        //    if (string.IsNullOrWhiteSpace(CreationDateTime))
        //        throw new MediatorException("InvalidData GrpHdr_CreDtTm Null.", 1038);
        //}
    }
}
