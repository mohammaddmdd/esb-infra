using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.Infra.Authorize.OAuth
{
    public interface IOAuthAuthorize : IAuthorize
    {
        Task<SubscriptionModel> EvaluationAsync(RequestResponseModel requestResponse, List<string> oAuthScopes = null);
    }
}
