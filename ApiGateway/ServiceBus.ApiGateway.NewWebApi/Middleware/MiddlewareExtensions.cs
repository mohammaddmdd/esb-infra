using Microsoft.AspNetCore.Builder;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Abstraction;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Extension;
using ServiceBus.ApiGateway.NewWebApi.Middleware.EventBus;

namespace ServiceBus.ApiGateway.NewWebApi.Middleware
{

    public static class MiddlewareExtensions
    {
        public static IAppBuilder UseDiagnostic(
            this IAppBuilder builder)
        {
            return builder.UseMiddleware<DiagnosticMiddleware>();
        }

        public static IAppBuilder UseRequestResponseIntercept(
            this IAppBuilder builder)
        {
            return builder.UseMiddleware<RequestResponseInterceptMiddleware>();
        }

        public static IAppBuilder UseException(
            this IAppBuilder builder)
        {
            return builder.UseMiddleware<ExceptionHandlerMiddleware>();
        }


        public static IAppBuilder UseRoute(
            this IAppBuilder builder)
        {
            return builder.UseMiddleware<RoutingMiddleware>();
        }

        public static IAppBuilder UseAuthenticationMiddleware(this IAppBuilder builder)
        {
            return builder.UseMiddleware<AuthenticationMiddleware>();
        }


        public static IAppBuilder UseAuthorizeMiddleware(this IAppBuilder builder)
        {
            return builder.UseMiddleware<AuthorizeMiddleware>();
        }


        public static IAppBuilder UseRequestPattern(this IAppBuilder builder)
        {
            return builder.UseMiddleware<RequestPatternMiddleware>();
        }

        public static IAppBuilder UseRuleEngineMiddleware(this IAppBuilder builder)
        {
            return builder.UseMiddleware<RuleEngineMiddleware>();
        }


        public static IAppBuilder UseCacheMiddleware(this IAppBuilder builder)
        {
            return builder.UseMiddleware<CacheMiddleware>();
        }

        public static IAppBuilder UseRedirectMiddleware(this IAppBuilder builder)
        {
            return builder.UseMiddleware<RedirectMiddleware>();
        }
        public static IAppBuilder UseMessageEnricher(this IAppBuilder builder)
        {
            return builder.UseMiddleware<MessageEnricherMiddleware>();
        }

        public static IAppBuilder UseEventMediator(this IAppBuilder builder)
        {
            return builder.UseMiddleware<EventMediatorMiddleware>();
        }
    }
}
