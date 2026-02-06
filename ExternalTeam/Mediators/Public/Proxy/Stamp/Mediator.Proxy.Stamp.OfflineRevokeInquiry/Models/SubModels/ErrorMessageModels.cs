using Newtonsoft.Json;

namespace Mediator.Proxy.Stamp.OfflineRevokeInquiry.Models.SubModels
{
    public class ErrorMessageResponse
    {
        public string Description { get; set; }

        public long? Code { get; set; }
    }

    public class ErrorMessageResult
    {
        public string Description { get; set; }

        public long? Code { get; set; }

        public static ErrorMessageResult Set(ErrorMessageResponse response)
        {
            if (response is null)
                return null;

            return new ErrorMessageResult
            {
                Description = response.Description,
                Code = response.Code,
            };
        }
    }
}
