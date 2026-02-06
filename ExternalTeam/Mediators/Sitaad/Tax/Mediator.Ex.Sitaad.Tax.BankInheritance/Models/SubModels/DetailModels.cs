using ServiceBus.ApiGateway.Core.Business.Mediator;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Tax.BankInheritance.Models.SubModels
{
    public class DetailResponse
    {
        [JsonProperty("sourceId")]
        public string SourceId { get; set; }

        [JsonProperty("createDate")]
        public string CreateDate { get; set; }

        [JsonProperty("validationStatus")]
        public string ValidationStatus { get; set; }

        [JsonProperty("validationFailedMessages")]
        public List<FailedMessageResponse> ValidationFailedMessages { get; set; }
    }

    public class DetailResult
    {
        public string SourceId { get; set; }

        public string CreateDate { get; set; }

        public string ValidationStatus { get; set; }

        public List<FailedMessageResult> ValidationFailedMessages { get; set; }

        public static DetailResult Set(DetailResponse detail)
        {
            if(detail is null)
                return null;
            return new DetailResult
            {
                SourceId = detail.SourceId,
                CreateDate = detail.CreateDate,
                ValidationStatus = detail.ValidationStatus,
                ValidationFailedMessages = detail.ValidationFailedMessages.AnyNotNull() ? detail.ValidationFailedMessages.Select(FailedMessageResult.Set).ToList() : new List<FailedMessageResult>()
            };
        }
    }
}
