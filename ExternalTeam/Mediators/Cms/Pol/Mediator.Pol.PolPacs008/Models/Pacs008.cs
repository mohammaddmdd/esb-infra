using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Pol.PolPacs008.Models
{
    [XmlRoot(ElementName = "pacs.008.001.01")]
    public class Pacs008
    {
        [XmlElement(ElementName = "GrpHdr")]
        public GroupHeader GroupHeader { get; set; }
        [XmlElement(ElementName = "CdtTrfTxInf")]
        public CreditTransferTransactionInformation CreditTransferTransactionInformation { get; set; }

        internal void Validate()
        {
            if (GroupHeader == null)
                throw new MediatorException("pacs.008.001.01_GrpHdr is null", 1038);

            if (CreditTransferTransactionInformation == null)
                throw new MediatorException("pacs.008.001.01_CdtTrfTxInf is null", 1038);

            GroupHeader.Validate();
            CreditTransferTransactionInformation.Validate();
        }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            GroupHeader?.AddToDictionary(dictionary);
            CreditTransferTransactionInformation?.AddToDictionary(dictionary);
        }
    }
}
