using Mediator.Ex.Chakad.PersistElecCheque.Calculator.Shared;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Mediator.Ex.Chakad.PersistElecCheque.Calculator.Models.SubModels
{
    public class BodyByte
    {
        public Cheque Cheque { get; set; }
        
    }
    public class Cheque
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public NotifKind NotifKind { get; set; }
    }

}
