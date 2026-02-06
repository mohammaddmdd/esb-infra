using Mediator.Dgt.Pod.CorePlatform.PayFacility.Models.ResponseModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.PayFacility.Models.ResultModels
{
    public class ResultPayFacility
    {
        public ResultDocument Document { get; set; }

        public static ResultPayFacility Create(ResponseFacility data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultPayFacility()
            {
                Document = ResultDocument.Create(data.Document, logger)
            };
        }
    }
}