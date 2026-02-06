using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Dgt.Core.Cheque.PersistPodElectronicChequeBook.Models.ResponseModels
{
    [XmlRoot(ElementName = "signers")]
    public class ResponseSigner
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }
}