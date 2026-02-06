using ServiceBus.ApiGateway.Core.Infra;
using ServiceBus.ApiGateway.Core.Infra.Configuration.Core.Interfaces;

namespace ServiceBus.ApiGateway.Infra.Options
{
    public class AppOptions<TOption> : IAppOptions<TOption> where TOption : class, new()
    {
        private readonly IOptions<TOption> option;

        public AppOptions(IOptions<TOption> option)
        {
            this.option = option;
        }

        public TOption Value => option.Value;
    }
}
