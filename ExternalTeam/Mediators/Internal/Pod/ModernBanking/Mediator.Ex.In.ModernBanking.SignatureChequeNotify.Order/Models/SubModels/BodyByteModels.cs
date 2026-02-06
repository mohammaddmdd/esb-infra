using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Mediator.Ex.In.ModernBanking.SignatureChequeNotify.Order.Models.SubModels
{
    public class BodyByte
    {
        public InputCheque Cheque { get; set; }
    }

    public class InputCheque
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public NotifKind? NotifKind { get; set; }
    }

    public enum NotifKind
    { 
        None = 0,
        PodRegister = 1,
        CGW = 2,
        PodVerify = 1001,
    }
}
