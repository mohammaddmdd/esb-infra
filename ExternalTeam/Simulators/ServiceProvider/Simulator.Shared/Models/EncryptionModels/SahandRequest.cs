using Simulator.Shared.Extensions;

namespace Simulator.Shared.Models.EncryptionModels
{
    public class SahandRequestBase
    {
        public string SahandPublicPem { get; set; }
        public string SharedSecret { get; set; }
        public string SahandUserName { get; set; }
        public string HostName { get; set; }
        public string PrivateKeyXml { get; set; }
        public string SahandUrl { get; set; }
    }
    public class SahandRequest : SahandRequestBase
    {
        public string InputData { get; set; }

        public static SahandRequest Map(SahandRequestGeneration model)
        {
            if (model is null)
                return null;
            return new SahandRequest
            {
                SahandPublicPem = model.SahandPublicPem,
                SahandUrl = model.SahandUrl,
                InputData = model.InputData.ToSafeJson(),
                SahandUserName = model.SahandUserName,
                HostName = model.HostName,
                PrivateKeyXml = model.PrivateKeyXml,
                SharedSecret = model.SharedSecret
            };
        }
    }
    public class SahandRequestGeneration : SahandRequestBase
    {
        public SahandObject InputData { get; set; }
    }
}
