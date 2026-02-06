using OpenTelemetry.Trace;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Samat.Relationships.Calculate.Models.SubModels
{
    public class ResultData
    {
        public List<EsbRelationsResponse> Relations { get; set; }

        public static ResultData Create(List<EsbRelationsResponse> relationsResponses)
        {
            if (relationsResponses is null)
                return null;

            return new ResultData
            {
                Relations = relationsResponses.AnyNotNull() ? relationsResponses.Select(EsbRelationsResponse.Create).ToList() : null
            };
        }
    }

    public class ResponseResultData
    {
        public List<RealPerson> RealPersons { get; set; }

        public LegalPerson LegalPersons { get; set; }
    }

    public class ResponseResultDataV3
    {
        public List<LinkResponse> Links { get; set; }

        public List<NodeResponse> Nodes { get; set; }
    }
}
