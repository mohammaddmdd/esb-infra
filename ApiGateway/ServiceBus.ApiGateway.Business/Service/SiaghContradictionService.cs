using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Configs;

namespace ServiceBus.ApiGateway.Business.Service
{
    public class SiaghContradictionService : BaseContradictionService<SiaghContradictionService>
    {
        public SiaghContradictionService(
            TransactionsContext transactionsContext,
            IMapper mapper,
            ContradictionOption contradictionOption,
            IConfiguration configuration,
            ILogger<BaseContradictionService<SiaghContradictionService>> logger)
            : base(contradictionOption, transactionsContext, logger, mapper, configuration) { }
    }
}
