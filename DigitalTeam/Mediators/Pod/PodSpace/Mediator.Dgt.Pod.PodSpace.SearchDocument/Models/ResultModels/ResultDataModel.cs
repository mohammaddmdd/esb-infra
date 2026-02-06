using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResultModels
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public ResultInnerResult Result { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.Reference,
                Result = ResultInnerResult.Create(response.Result, logger)
            };
        }
    }
}