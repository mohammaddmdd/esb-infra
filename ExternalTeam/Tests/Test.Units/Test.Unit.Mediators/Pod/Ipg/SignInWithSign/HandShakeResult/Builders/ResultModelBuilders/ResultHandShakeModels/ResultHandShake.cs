using Newtonsoft.Json;

namespace Test.Unit.Mediators.Pod.Ipg.SignInWithSign.HandShakeResult.Builders.ResultModelBuilders.ResultHandShakeModels
{
    internal class ResultHandShake
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataHandShake ResultData { get; set; }
    }
}