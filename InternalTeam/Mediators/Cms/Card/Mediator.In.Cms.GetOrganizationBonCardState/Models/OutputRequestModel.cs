using System.Collections.Generic;

namespace Mediator.In.Cms.GetOrganizationBonCardState.Models
{
    public class OutputRequestModel
    {
        public static Dictionary<string, string> Create(InputRequestModel requestItem, string username, string password)
        {
            
            return new Dictionary<string, string>
             {
                   { "serviceName", "getOrganizationBonCardState" },
                   { "userName", username },
                   { "password", password },
                   { "customerNumber", requestItem.CustomerNumber },
                   { "organizationId", requestItem.OrganizationId.ToString() },
                   { "cardPAN", requestItem.CardNumber },
                   
             };
        }
    }
}
