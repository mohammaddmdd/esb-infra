
namespace Test.Unit.Mediators.Pod.Ipg.SignInWithSign.HandShakeResult.Builders.ResultModelBuilders.ResultHandShakeModels
{
    internal class ResultDataHandShake
    {
        public string KeyId { get; set; }

        public string Algorithm { get; set; }

        public long? ExpiresIn { get; set; }

        public string KeyFormat { get; set; }

        public string PublicKey { get; set; }
    }
}