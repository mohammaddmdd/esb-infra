namespace Mediator.Ex.Nix.TosanShahkar.ServiceIdMatchingEnc.Models.SubModels
{
    public class ResultData
    {
        public string Result { get; set; }

        public string RequestId { get; set; }

        public long? Response { get; set; }

        public string Comment { get; set; }

        public string Id { get; set; }

        public static ResultData CreateSuccess(ResponseData data, string requestId)
        {
            if (data is null || string.IsNullOrWhiteSpace(requestId))
                return null;

            return new ResultData
            {
                Result = data.Result,
                RequestId = requestId,
                Response = data.Response,
                Comment = data.Comment,
                Id = null
            };
        }

        public static ResultData CreateUnSuccess(string requestId, long? response, string result, string comment)
        {
            if (string.IsNullOrWhiteSpace(requestId) || string.IsNullOrWhiteSpace(comment) || response is null)
                return null;

            return new ResultData
            {
                Result = result,
                RequestId = requestId,
                Response = response,
                Comment = comment,
                Id = null
            };
        }
    }
}
