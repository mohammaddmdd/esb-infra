using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Abstraction;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Infra.RequestProccess.Extension
{
    public static class UseExtensions
    {

        public static IAppBuilder Use(this IAppBuilder app, Func<RequestContext, Func<Task>, Task> middleware)
        {
            return app.Use(next =>
            {
                return context =>
                {
                    Func<Task> simpleNext = () => next(context);
                    return middleware(context, simpleNext);
                };
            });
        }

        public static IAppBuilder Use(this IAppBuilder app, Func<RequestContext,EsbRequestDelegate,Task> middleware)
        {
            return app.Use(next => context => middleware(context, next)); 
        }
    }
}
