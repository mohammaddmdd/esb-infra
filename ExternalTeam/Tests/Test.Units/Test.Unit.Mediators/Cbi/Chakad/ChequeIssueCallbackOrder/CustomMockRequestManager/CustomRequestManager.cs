using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCallbackOrder.Models;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCallbackOrder.Models.SubModels;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCallbackOrder.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCallbackOrder.CustomMockRequestManager
{
    public class CustomRequestManager : MockRequestManager
    {
        public override Task<EsbCacheItem> GetCachedRequest(string cacheKey, bool disableDb = false)
        {
            var esbCachedItem = new EsbCacheItem()
            {
                Response = BaseRequestModelBuilder.ChequeIssueCachedInputRequestTest.ToJson(),
            };

            return Task.FromResult(esbCachedItem);
        }
    }
}
