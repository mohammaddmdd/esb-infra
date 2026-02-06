using Newtonsoft.Json;

namespace Mediator.In.Core.GetTopicInfo.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string TopicCode { get; set; }
    }
}

