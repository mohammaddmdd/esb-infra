using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Cms.GetOrganizationBonCards.Models
{
    public class OutputRequestModel
    {
        public static Dictionary<string, string> Create(InputRequestModel inputRequest, string username, string password)
        {
            return new Dictionary<string, string>
            {
                { "userName", username },
                { "password", password },
                { "serviceName", Consts.ServiceName },
                { "customerNumber", inputRequest.CustomerNumber },
                { "organizationId", inputRequest.OrganizationId.ToSafeString() },
                { "cardPAN", inputRequest.CardNumber },
                { "issueDateFrom", inputRequest.IssueDateFrom },
                { "issueDateTo", inputRequest.IssueDateTo },
                { "cardState", inputRequest.CardState.ToSafeString() },
                { "firstResult", inputRequest.FirstResult.ToSafeString() },
                { "maxResult", inputRequest.MaxResult.ToSafeString() },
                { "organizationCode", inputRequest.OrganizationCode.ToSafeString() }
            };
        }
    }
}
