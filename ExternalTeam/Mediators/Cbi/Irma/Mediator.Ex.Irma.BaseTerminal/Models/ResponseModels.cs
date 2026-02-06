using System.Xml.Serialization;

namespace Mediator.Ex.Irma.BaseTerminal.Models
{
    [XmlRoot(ElementName = "SyncDBChangesResponse", Namespace = "http://tempuri.org/")]
    public class SyncDBChangesResponse
    {
        [XmlElement(ElementName = "SyncDBChangesResult", Namespace = "http://tempuri.org/")]
        public string SyncDBChangesResult { get; set; }        
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://www.w3.org/2003/05/soap-envelope")]
    public class Body
    {
        [XmlElement(ElementName = "SyncDBChangesResponse", Namespace = "http://tempuri.org/")]
        public SyncDBChangesResponse SyncDBChangesResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://www.w3.org/2003/05/soap-envelope")]
    public class Response
    {
        [XmlElement(ElementName = "Body", Namespace = "http://www.w3.org/2003/05/soap-envelope")]
        public Body Body { get; set; }
    }    
}
