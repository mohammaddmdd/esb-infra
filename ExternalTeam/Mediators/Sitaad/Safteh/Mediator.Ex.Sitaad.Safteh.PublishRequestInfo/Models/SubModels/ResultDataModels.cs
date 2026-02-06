using Mediator.Ex.Sitaad.Safteh.PublishRequestInfo.Models.SubModels;
using System;

namespace Mediator.Ex.Sitaad.Safteh.PublishRequestInfo.Models
{
    public class ResultData
    {
        public string RequestId { get; set; }

        public string UnSignedPdf { get; set; }

        public string Message { get; set; }

        public RequestDtoResult RequestDTO { get; set; }

        public static ResultData Create(Info info)
        {
            if (info == null) return null;
            return new ResultData
            {
                RequestId = info.RequestId,
                UnSignedPdf = info.UnSignedPdf,
                Message = info.Message,
                RequestDTO = RequestDtoResult.Create(info.RequestDTO)
            };
        }
    }
}
