using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Dgt.Core.Cheque.PersistPodElectronicChequeBook.Models.ResponseModels
{
    [XmlRoot(ElementName = "accountOwners")]
    public class ResponseAccountOwner
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }
}