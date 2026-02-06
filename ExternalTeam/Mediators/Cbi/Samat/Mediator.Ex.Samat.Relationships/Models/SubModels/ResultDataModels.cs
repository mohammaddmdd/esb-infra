using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Samat.Relationships.Models.SubModels
{
    public class ResultData
    {
        public List<RealPersonResult> RealPersons { get; set; }

        public LegalPersonResult LegalPersons { get; set; }

        public static ResultData Set(ResponseResult response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                RealPersons = response.RealPeople.AnyNotNull()
                ? response.RealPeople.Select(RealPersonResult.Set).ToList()
                : new List<RealPersonResult> { },
                LegalPersons = LegalPersonResult.Set(response.LegalPerson),
            };
        }
    }
}
