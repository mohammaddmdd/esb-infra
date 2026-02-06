using Mediator.Pol.PolPacs008.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace Mediator.Pol.PolPacs008
{
    [XmlRoot(ElementName = "Document")]
    public class RequestModel
    {
        [XmlElement(ElementName = "pacs.008.001.01")]
        public Pacs008 Pacs008 { get; set; }

        internal void Validate()
        {
            if (Pacs008 == null)
                throw new MediatorException("Document_pacs.008.001.01 is null", 1038);

            Pacs008.Validate();
        }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            Pacs008?.AddToDictionary(dictionary);
        }
    }
}
