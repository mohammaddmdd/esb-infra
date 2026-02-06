using Simulator.Shared.Extensions;

namespace Simulator.Shared.Models.EncryptionModels
{
    public class HarimRequestBase
    {
        public string HarimPublicPem { get; set; }
        public string SharedSecret { get; set; }
        public string HarimUserName { get; set; }
        public string HostName { get; set; }
        public string PrivateKeyXml { get; set; }
        public string HarimUrl { get; set; }
    }
    public class HarimRequest : HarimRequestBase
    {
        public string InputData { get; set; }

        public static HarimRequest Map(HarimRequestGeneration model)
        {
            if (model is null)
                return null;
            return new HarimRequest
            {
                HarimPublicPem = model.HarimPublicPem,
                HarimUrl = model.HarimUrl,
                InputData = model.InputData.ToSafeJson(),
                HarimUserName = model.HarimUserName,
                HostName = model.HostName,
                PrivateKeyXml = model.PrivateKeyXml,
                SharedSecret = model.SharedSecret
            };
        }
    }
    public class HarimRequestGeneration : HarimRequestBase
    {
        public Rootobject InputData { get; set; }
    }
}
