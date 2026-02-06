using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAhval.GetImageSmart.Models.SubModels
{
    public interface IResultData { }
    public class SuccessResultData : IResultData
    {
        public string Image { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public object Exceptions { get; set; }

        public string TraceId { get; set; }

        public static SuccessResultData Set(string image, object exception = null, string traceId = null)
        {
            if (string.IsNullOrWhiteSpace(image) && string.IsNullOrWhiteSpace(traceId))
                return null;

            return new SuccessResultData
            {
                Image = image,
                Exceptions = exception,
                TraceId = traceId
            };
        }
    }

    public class UnsuccessResultData : IResultData
    {        
        public string TraceId { get; set; }

        public static UnsuccessResultData Set(string traceId = null)
        {
            if (string.IsNullOrWhiteSpace(traceId))
                return null;

            return new UnsuccessResultData
            {                
                TraceId = traceId
            };
        }
    }
}
