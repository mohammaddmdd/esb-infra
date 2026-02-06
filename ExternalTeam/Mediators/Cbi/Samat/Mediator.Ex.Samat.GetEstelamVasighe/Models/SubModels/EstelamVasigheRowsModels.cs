using System.Xml.Serialization;
using Mediator.Ex.Samat.GetEstelamVasighe.Extensions;

namespace Mediator.Ex.Samat.GetEstelamVasighe.Models.SubModels
{
    [XmlRoot(ElementName = "EstelamVasigheRow", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class EstelamVasigheRowResponse
    {
        [XmlElement(ElementName = "Amount", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string Amount { get; set; }

        [XmlElement(ElementName = "Priority", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string Priority { get; set; }

        [XmlElement(ElementName = "Type", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string Type { get; set; }
    }

    public class PureEstelamVasigheRowResult
    {
        public string Amount { get; set; }
        public string Priority { get; set; }
        public string Type { get; set; }

        public static PureEstelamVasigheRowResult Set(EstelamVasigheRowResponse response)
        {
            if (response is null) return null;

            return new PureEstelamVasigheRowResult()
            {
                Amount = response.Amount?.ToNull(),
                Priority = response.Priority?.ToNull(),
                Type = response.Type?.ToNull()
            };
        }
    }

    public class EstelamVasigheRowResult
    {
        public string Amount { get; set; }
        public string Priority { get; set; }
        public string Type { get; set; }

        public static EstelamVasigheRowResult Set(EstelamVasigheRowResponse response)
        {
            if (response is null) return null;

            return new EstelamVasigheRowResult()
            {
                Amount = response.Amount?.ToNull(),
                Priority = response.Priority?.ToNull(),
                Type = response.Type?.ToNull()
            };
        }
    }
}
