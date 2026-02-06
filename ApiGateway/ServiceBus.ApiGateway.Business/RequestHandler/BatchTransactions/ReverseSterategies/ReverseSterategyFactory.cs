using ServiceBus.ApiGateway.Business.Requesthandler.BatchTransactions.ReverseSterategies.Sterategies;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.Business.Requesthandler.BatchTransactions.ReverseSterategies
{
    public class ReverseSterategyFactory
    {
        public static IBatchTransactionReverseSterategy Create(ModuleApiModel moduleApi)
        {
            if (moduleApi.EnableTransactionReverseGroup)//enableBatchReverseOnBatchTransctions
                return new ReverseOnFailSterategy();

            return new NullObjectReverseSterategy();
        }
    }
}
