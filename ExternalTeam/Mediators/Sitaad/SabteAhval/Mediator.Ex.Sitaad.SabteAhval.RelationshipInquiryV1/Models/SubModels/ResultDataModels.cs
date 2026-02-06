using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Models.SubModels
{
    public class ResultData
    {
        public List<PersonInfoResult> Payload { get; set; }

        public string Status { get; set; }

        public static ResultData Set(Data data)
        {
            if (data is null)
                return null;

            return new ResultData
            {
                Status = data.Status,
                Payload = data.Payload.AnyNotNull() 
                ? data.Payload.Select(PersonInfoResult.Set).ToList() 
                : null
            };
        }
    }
}
