
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.GetPersonImageSmart.Models.SubModels
{
    public class Data
    {
        [JsonProperty("getImageSmartResponse")]
        public GetImageSmartResponse GetImageSmartResponse { get; set; }

        [JsonProperty("Fault")]
        public Fault Fault { get; set; }
    }

    public class XmlData
    {
        [JsonProperty("S:Envelope")]
        public Envelope Envelope { get; set; }
    }

    public class Envelope
    {
        [JsonProperty("xmlns:S")]
        public string XmlHeader { get; set; }

        [JsonProperty("S:body")]
        public Body Body { get; set; }
    }

    public class Body
    {
        [JsonProperty("ns0:getImageSmartResponse")]
        public XmlGetImageSmartResponse XmlGetImageSmartResponse { get; set; }
    }

    public class XmlGetImageSmartResponse
    {
        [JsonProperty("xmlns:ns0")]
        public string Xmlns { get; set; }

        [JsonProperty("return")]
        public Return Return { get; set; }
    }
}
