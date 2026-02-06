using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Configs;

namespace ServiceBus.ApiGateway.Business.Service
{
    public class IssueDocForPasargadToPodContradictionService : BaseContradictionService<IssueDocForPasargadToPodContradictionService>
    {
        public IssueDocForPasargadToPodContradictionService(
             TransactionsContext transactionsContext,
                IMapper mapper,
                ContradictionOption contradictionOption,
                IConfiguration configuration,
            ILogger<BaseContradictionService<IssueDocForPasargadToPodContradictionService>> logger)
            : base(contradictionOption, transactionsContext, logger, mapper, configuration) { }
    }

}
