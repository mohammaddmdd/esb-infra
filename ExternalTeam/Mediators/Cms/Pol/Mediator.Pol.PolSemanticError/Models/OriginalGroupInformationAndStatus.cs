using System.Collections.Generic;
using System.Xml.Serialization;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Pol.PolSemanticError.Models
{
    [XmlRoot(ElementName = "OrgnlGrpInfAndSts")]
    public class OriginalGroupInformationAndStatus
    {
        [XmlElement(ElementName = "OrgnlMsgId")]
        public string OriginalMessageIdentification { get; set; }

        [XmlElement(ElementName = "OrgnlMsgNmId")]
        public string OriginalMessageNameIdentification { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("originalMessageIdentification", OriginalMessageIdentification);
            dictionary.Add("originalMessageNameIdentification", OriginalMessageNameIdentification);
        }

        internal void ValidateRequest()
        {
            //if (string.IsNullOrWhiteSpace(OriginalMessageIdentification))
            //    throw new MediatorException("InvalidData OrgnlGrpInfAndSts_OrgnlMsgId Null.", 1038);
            if (string.IsNullOrWhiteSpace(OriginalMessageNameIdentification))
                throw new MediatorException("InvalidData OrgnlGrpInfAndSts_OrgnlMsgNmId Null.", 1038);
        }
    }
}
