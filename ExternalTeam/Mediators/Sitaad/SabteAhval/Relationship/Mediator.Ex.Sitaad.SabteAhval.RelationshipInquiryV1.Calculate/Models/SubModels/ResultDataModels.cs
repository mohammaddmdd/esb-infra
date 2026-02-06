using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Calculate.Models.SubModels
{
    public class ResponseResultData
    {
        public List<PersonInfoResult> Payload { get; set; }
    }

    public class ResultData
    {
        public List<EsbRelationsResponse> Relations { get; set; }

        public static ResultData Create(List<EsbRelationsResponse> relationsResponses)
        {
            if(relationsResponses is null)
                return null;

            return new ResultData 
            {
                Relations = relationsResponses.AnyNotNull() ? relationsResponses.Select(EsbRelationsResponse.Create).ToList() : null
            };                        
        }
    }
}
