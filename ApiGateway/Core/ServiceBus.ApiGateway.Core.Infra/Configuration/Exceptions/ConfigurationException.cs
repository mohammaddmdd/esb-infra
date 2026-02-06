using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Exceptions;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Models;

namespace ServiceBus.ApiGateway.Core.Infra.Configuration.Exceptions
{
    internal class ConfigurationException : ServerException
    {
        private const string ErrorCodePrefix = "Cnfg_";

        public ConfigurationException(string code, string logMessage)
            : base(new ExceptionMessage(ErrorCodePrefix + code, logMessage))
        {
        }

        internal static ConfigurationException OptionNotInt(string value, string name)
            => new ConfigurationException("1", $"value '{value}' for property '{name}' must be int");

        internal static ConfigurationException OptionNotBool(string value, string name)
            => new ConfigurationException("2", $"value '{value}' for property '{name}' must be bool");

        internal static ConfigurationException OptionNotSupported(string type, string name)
            => new ConfigurationException("3", $"type '{type}' for property '{name}' not supported in config");

        internal static ConfigurationException ConfigIsAlreadyBuilt
           => new ConfigurationException("4", "Can't add option after configuration builder has been built");

        internal static ConfigurationException DuplicateKey(string key)
            => new ConfigurationException("5", $"{key} already exists in the config");
    }
}