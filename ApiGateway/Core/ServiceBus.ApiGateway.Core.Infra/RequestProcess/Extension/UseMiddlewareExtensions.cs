using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Abstraction;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Implementation;

namespace ServiceBus.ApiGateway.Core.Infra.RequestProcess.Extension
{

    public static class UseMiddlewareExtensions
    {
        internal const string InvokeMethodName = "Invoke";
        internal const string InvokeAsyncMethodName = "InvokeAsync";

        private static readonly MethodInfo GetServiceInfo = typeof(UseMiddlewareExtensions).GetMethod(nameof(GetService), BindingFlags.NonPublic | BindingFlags.Static);

        public static IAppBuilder UseMiddleware<TMiddleware>(this IAppBuilder app, params object[] args)
        {
            return app.UseMiddleware(typeof(TMiddleware), args);
        }

        public static IAppBuilder UseMiddleware(this IAppBuilder app, Type middleware, params object[] args)
        {
            if (typeof(IEsbMiddleware).GetTypeInfo().IsAssignableFrom(middleware.GetTypeInfo()))
            {
                // IMiddleware doesn't support passing args directly since it's
                // activated from the container
                if (args.Length > 0)
                {
                    throw new NotSupportedException("FormatException_UseMiddlewareExplicitArgumentsNotSupported");
                }

                return UseMiddlewareInterface(app, middleware);
            }

            var applicationServices = app.ApplicationServices;

            return app.Use(next =>
            {
                var methods = middleware.GetMethods(BindingFlags.Instance | BindingFlags.Public);
                var invokeMethods = methods.Where(m =>
                    string.Equals(m.Name, InvokeMethodName, StringComparison.Ordinal)
                    || string.Equals(m.Name, InvokeAsyncMethodName, StringComparison.Ordinal)
                ).ToArray();

                if (invokeMethods.Length > 1)
                {
                    throw new InvalidOperationException("FormatException_UseMiddleMutlipleInvokes");
                }

                if (invokeMethods.Length == 0)
                {
                    throw new InvalidOperationException("FormatException_UseMiddlewareNoInvokeMethod");
                }

                var methodInfo = invokeMethods[0];
                if (!typeof(Task).IsAssignableFrom(methodInfo.ReturnType))
                {
                    throw new InvalidOperationException("FormatException_UseMiddlewareNonTaskReturnType");
                }

                var parameters = methodInfo.GetParameters();
                if (parameters.Length == 0 || parameters[0].ParameterType != typeof(RequestContext))
                {
                    throw new InvalidOperationException("FormatException_UseMiddlewareNoParameters");
                }

                var ctorArgs = new object[args.Length + 1];
                ctorArgs[0] = next;
                Array.Copy(args, 0, ctorArgs, 1, args.Length);
                var instance = ActivatorUtilities.CreateInstance(app.ApplicationServices, middleware, ctorArgs);
                if (parameters.Length == 1)
                {
                    return (EsbRequestDelegate)methodInfo.CreateDelegate(typeof(EsbRequestDelegate), instance);
                }

                var factory = Compile<object>(methodInfo, parameters);

                return context =>
                {
                    if (context.RequestServices == null && applicationServices == null)
                    {
                        throw new InvalidOperationException("FormatException_UseMiddlewareIServiceProviderNotAvailable");
                    }


                    IServiceProvider sp = null;
                    IServiceScope scope = null;

                    if(context.RequestServices != null)
                    {
                        sp = context.RequestServices;
                        scope = context.Scope;
                    }
                    else if(context.ContextBuildFromQueuePath)
                    {
                        sp = applicationServices;
                        scope = applicationServices.CreateScope();

                        context.RequestServices = applicationServices;
                        context.Scope = scope;
                    }
                    else
                    {
                        sp = applicationServices;
                        scope = applicationServices.CreateScope();
                    }
                    
                    return factory(instance, context, sp, scope);
                };
            });
        }

        private static IAppBuilder UseMiddlewareInterface(IAppBuilder app, Type middlewareType)
        {
            return app.Use(next =>
            {
                return async context =>
                {
                    var middlewareFactory = (IEsbMiddlewareFactory)context.RequestServices.GetService(typeof(IEsbMiddlewareFactory));
                    if (middlewareFactory == null)
                    {
                        // No middleware factory
                        throw new InvalidOperationException("FormatException_UseMiddlewareNoMiddlewareFactory");
                    }

                    var middleware = middlewareFactory.Create(middlewareType);
                    if (middleware == null)
                    {
                        // The factory returned null, it's a broken implementation
                        throw new InvalidOperationException("FormatException_UseMiddlewareUnableToCreateMiddleware");
                    }

                    try
                    {
                        await middleware.InvokeAsync(context, next);
                    }
                    finally
                    {
                        middlewareFactory.Release(middleware);
                    }
                };
            });
        }

        private static Func<T, RequestContext, IServiceProvider, IServiceScope, Task> Compile<T>(MethodInfo methodInfo, ParameterInfo[] parameters)
        {
            #region commebtedCode
            // If we call something like
            //
            // public class Middleware
            // {
            //    public Task Invoke(HttpContext context, ILoggerFactory loggerFactory)
            //    {
            //
            //    }
            // }
            //

            // We'll end up with something like this:
            //   Generic version:
            //
            //   Task Invoke(Middleware instance, HttpContext httpContext, IServiceProvider provider)
            //   {
            //      return instance.Invoke(httpContext, (ILoggerFactory)UseMiddlewareExtensions.GetService(provider, typeof(ILoggerFactory));
            //   }

            //   Non generic version:
            //
            //   Task Invoke(object instance, HttpContext httpContext, IServiceProvider provider)
            //   {
            //      return ((Middleware)instance).Invoke(httpContext, (ILoggerFactory)UseMiddlewareExtensions.GetService(provider, typeof(ILoggerFactory));
            //   }
            #endregion

            var middleware = typeof(T);

            var httpContextArg = Expression.Parameter(typeof(RequestContext), "context");
            var providerArg = Expression.Parameter(typeof(IServiceProvider), "serviceProvider");
            var scopeArg = Expression.Parameter(typeof(IServiceScope), "serviceScope");
            var instanceArg = Expression.Parameter(middleware, "middleware");

            var methodArguments = new Expression[parameters.Length];
            methodArguments[0] = httpContextArg;
            for (int i = 1; i < parameters.Length; i++)
            {
                var parameterType = parameters[i].ParameterType;
                if (parameterType.IsByRef)
                {
                    throw new NotSupportedException("FormatException_InvokeDoesNotSupportRefOrOutParams");
                }

                var parameterTypeExpression = new Expression[]
                {
                    scopeArg,
                    Expression.Constant(parameterType, typeof(Type)),
                    Expression.Constant(methodInfo.DeclaringType, typeof(Type))
                };

                var getServiceCall = Expression.Call(GetServiceInfo, parameterTypeExpression);
                methodArguments[i] = Expression.Convert(getServiceCall, parameterType);
            }

            Expression middlewareInstanceArg = instanceArg;
            if (methodInfo.DeclaringType != typeof(T))
            {
                middlewareInstanceArg = Expression.Convert(middlewareInstanceArg, methodInfo.DeclaringType);
            }

            var body = Expression.Call(middlewareInstanceArg, methodInfo, methodArguments);

            var lambda = Expression.Lambda<Func<T, RequestContext, IServiceProvider, IServiceScope, Task>>(body, instanceArg, httpContextArg, providerArg, scopeArg);

            return lambda.Compile();
        }

        private static object GetService(IServiceScope scope, Type type, Type middleware)
        {
            try
            {
                //var scope = sp.CreateScope();
                //var scope = ((IServiceProviderDecorator)sp).Scope;
                var service = scope.ServiceProvider.GetService(type);
                if (service == null)
                {
                    throw new InvalidOperationException("FormatException_InvokeMiddlewareNoService");
                }

                return service;

            }
            catch (System.Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
    }
}