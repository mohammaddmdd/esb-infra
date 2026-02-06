using System.Collections.Generic;
using System.Xml.Serialization;
using Mediator.Pol.PolSemanticError.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Pol.PolSemanticError
{
    [XmlRoot(ElementName = "Document")]
    public class RequestModel
    {
        internal bool IsRejecting()
        {

            return (FIToFIPmtStsRpt?.TransactionInformationAndStatus?.TransactionStatus?.ToLower()).ToSafeString().Contains("rjct")
                   &&
                   (FIToFIPmtStsRpt?.OriginalGroupInformationAndStatus?.OriginalMessageNameIdentification?.ToLower()).Contains("pacs.008");
        }
        [XmlElement(ElementName = "FIToFIPmtStsRpt")]
        public FIToFIPmtStsRpt FIToFIPmtStsRpt { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            FIToFIPmtStsRpt.AddPropertiesAsDictionary(dictionary);
        }

        internal void ValidateRequest()
        {
            if (FIToFIPmtStsRpt == null)
                throw new MediatorException("InvalidData Req Null.", 1038);

            FIToFIPmtStsRpt.ValidateRequest();
        }
    }

    [XmlRoot(ElementName = "FIToFIPmtStsRpt")]
    public class FIToFIPmtStsRpt
    {
        [XmlElement(ElementName = "GrpHdr")]
        public GroupHeader GroupHeader { get; set; }

        [XmlElement(ElementName = "OrgnlGrpInfAndSts")]
        public OriginalGroupInformationAndStatus OriginalGroupInformationAndStatus { get; set; }

        [XmlElement(ElementName = "TxInfAndSts")]
        public TransactionInformationAndStatus TransactionInformationAndStatus { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            GroupHeader?.AddPropertiesAsDictionary(dictionary);
            OriginalGroupInformationAndStatus?.AddPropertiesAsDictionary(dictionary);
            TransactionInformationAndStatus?.AddPropertiesAsDictionary(dictionary);
        }

        internal void ValidateRequest()
        {
            //if (GroupHeader == null)
            //    throw new MediatorException("InvalidData GrpHdr Null.", 1038);
            if (OriginalGroupInformationAndStatus == null)
                throw new MediatorException("InvalidData OrgnlGrpInfAndSts Null.", 1038);
            if (TransactionInformationAndStatus == null)
                throw new MediatorException("InvalidData TxInfAndSts Null.", 1038);

            //GroupHeader.ValidateRequest();
            OriginalGroupInformationAndStatus.ValidateRequest();
            TransactionInformationAndStatus.ValidateRequest();
        }
    }
}
