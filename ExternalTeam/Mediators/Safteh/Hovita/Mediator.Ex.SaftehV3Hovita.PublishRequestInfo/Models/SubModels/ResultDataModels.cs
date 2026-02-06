using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.PublishRequestInfo.Models.SubModels
{
    public class ResultData
    {
        public string RequestId { get; set; }

        public string UnSignedPdf { get; set; }

        public string Message { get; set; }

        public RequestDtoResult RequestDTO { get; set; }

        public static ResultData Create(Info info)
        {
            if (info is null)
                return null;

            return new ResultData
            {
                RequestDTO = RequestDtoResult.Create(info.RequestDTO),
                UnSignedPdf = info.UnSignedPdf,
                RequestId = info.RequestId,
                Message = info.Message
            };
        }
    }
}
