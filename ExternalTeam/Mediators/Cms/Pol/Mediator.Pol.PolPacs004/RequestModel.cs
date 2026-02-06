using Mediator.Pol.PolPacs004.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Pol.PolPacs004
{
    [XmlRoot(ElementName = "Document")]
    public class RequestModel
    {
        [XmlElement(ElementName = "pacs.004.001.01")]
        public Pacs004 Pacs004 { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            Pacs004?.AddToDictionary(dictionary);
        }

        internal void Validate()
        {
            if (Pacs004 == null)
                throw new MediatorException("pacs004 is null", 1038);

            Pacs004.Validate();
        }
    }
}
