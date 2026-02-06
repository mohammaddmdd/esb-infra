using System.Reflection;
using ServiceBus.ApiGateway.Core.Infra.Configuration.Core.Interfaces;
using ServiceBus.ApiGateway.Core.Infra.Configuration.Exceptions;

namespace ServiceBus.ApiGateway.Core.Infra.Configuration.Concretes
{
    public class Options<TOptions> : IOptions<TOptions> where TOptions : class, new()
    {
        private TOptions _value;
        public TOptions Value
        {
            get
            {
                if (_value == null)
                {
                    _value = new TOptions();

                    foreach (PropertyInfo pi in typeof(TOptions).GetProperties())
                    {
                        if (pi.PropertyType == typeof(int))
                        {
                            if (int.TryParse(Configuration.Settings[pi.Name], out var i))
                            {
                                pi.SetValue(_value, i);
                            }
                            else
                            {
                                ConfigurationException.OptionNotInt(Configuration.Settings[pi.Name], pi.Name).LogAndThrow();
                                return null;
                            }
                        }
                        else if (pi.PropertyType == typeof(bool))
                        {
                            if (bool.TryParse(Configuration.Settings[pi.Name], out var i))
                            {
                                pi.SetValue(_value, i);
                            }
                            else
                            {
                                ConfigurationException.OptionNotBool(Configuration.Settings[pi.Name], pi.Name).LogAndThrow();
                                return null;
                            }
                        }
                        else if (pi.PropertyType == typeof(string))
                        {
                            pi.SetValue(_value, Configuration.Settings[pi.Name]);
                        }
                        else
                        {
                            ConfigurationException.OptionNotSupported(pi.PropertyType.Name, pi.Name).LogAndThrow();
                            return null;
                        }
                    }
                }
                return _value;
            }
        }
    }
}