using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Pol.PolPacs004.Models
{
    [XmlRoot(ElementName = "pacs.004.001.01")]
    public class Pacs004
    {
        [XmlElement(ElementName = "GrpHdr")]
        public GroupHeader GroupHeader { get; set; }
        [XmlElement(ElementName = "TxInf")]
        public TransactionInformation TransactionInformation { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            GroupHeader?.AddToDictionary(dictionary);
            TransactionInformation?.AddToDictionary(dictionary);
        }

        internal void Validate()
        {
            if (GroupHeader == null)
                throw new MediatorException("pacs004_GrpHdr is null", 1038);

            if (TransactionInformation == null)
                throw new MediatorException("pacs004_TxInf is null", 1038);

            GroupHeader.Validate();
            TransactionInformation.Validate();
        }
    }
}
