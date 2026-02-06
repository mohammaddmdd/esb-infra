using Microsoft.Owin;
using SimpleInjector;
using SimpleInjector.Lifestyles;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.DI
{
    public class DependencyInjectionScopeCreatorMiddleware : OwinMiddleware
    {
        private readonly Container _container;

        public DependencyInjectionScopeCreatorMiddleware(OwinMiddleware next, Container container): base(next)
        {
                _container = container;
        }

        public override async Task Invoke(IOwinContext context)
        {

            //await Task.Delay(2000000000);

            using (AsyncScopedLifestyle.BeginScope(_container))
            using (_container.GetInstance<ScopeAccessor>().ServiceScope)
            {
                await Next.Invoke(context);
            }
        }
    }
}
