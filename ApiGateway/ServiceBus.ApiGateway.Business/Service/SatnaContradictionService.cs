using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Configs;

namespace ServiceBus.ApiGateway.Business.Service
{
    public class SatnaContradictionService : BaseContradictionService<SatnaContradictionService>
    {
        public SatnaContradictionService(
            TransactionsContext transactionsContext,
            IMapper mapper,
            ContradictionOption contradictionOption,
            IConfiguration configuration,
            ILogger<BaseContradictionService<SatnaContradictionService>> logger)
            : base(contradictionOption, transactionsContext, logger, mapper, configuration) { }
    }
}
