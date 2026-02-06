using ServiceBus.ApiGateway.Core.Infra.DependencyInjector.Core.Enums;
using ServiceBus.ApiGateway.Core.Infra.DependencyInjector.Core.Interfaces;
using ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces;
using ServiceBus.ApiGateway.Core.Infra.Utility.Concretes;
using ServiceBus.ApiGateway.Infra.Utility.Concretes;

namespace ServiceBus.ApiGateway.Core.Infra.Utility.Configs
{
    public static class InjectorExtensions
    {
        public static IInjector RegisterFinxUtil(this IInjector injector)
        {
            
            injector.Register<IDateTimeUtil, DateTimeUtil>(InjectorLifestyle.Singleton);
            injector.Register<IEncryptionUtil, EncryptionUtil>(InjectorLifestyle.Singleton);
            injector.Register<IEnumUtil, EnumUtil>(InjectorLifestyle.Singleton);
            injector.Register<IImageUtil, ImageUtil>(InjectorLifestyle.Singleton);
            injector.Register<IValidationUtil, ValidationUtil>(InjectorLifestyle.Singleton);
            injector.Register<IJsonUtil, JsonUtil>(InjectorLifestyle.Singleton);
            injector.Register<IHashUtil, HashUtil>(InjectorLifestyle.Singleton);
            injector.Register<ISignatureUtil, SignatureUtil>(InjectorLifestyle.Singleton);
           // injector.Register<IAntiXSSUtil, AntiXSSUtil>(InjectorLifestyle.Singleton);
            injector.Register<IClientIpUtil, ClientIpUtil>(InjectorLifestyle.Singleton);

            return injector;
        }
    }
}