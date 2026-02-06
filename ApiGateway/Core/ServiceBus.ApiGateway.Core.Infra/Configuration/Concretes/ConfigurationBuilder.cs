using Newtonsoft.Json;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Linq;
using ConfigurationException = ServiceBus.ApiGateway.Core.Infra.Configuration.Exceptions.ConfigurationException;

namespace ServiceBus.ApiGateway.Core.Infra.Configuration.Concretes
{
    public class ConfigurationBuilder
    {
        public ConfigurationBuilder()
        {
            _options = new Dictionary<string, string>();
        }

        private readonly Dictionary<string, string> _options;

        public bool AllowOverride { get; set; }
        public bool HasBeenBuilt { get; set; }

        public ConfigurationBuilder AddOption(string key, string value)
        {
            if (HasBeenBuilt)
            {
                ConfigurationException.ConfigIsAlreadyBuilt.LogAndThrow();
                return null;
            }

            if (!AllowOverride && _options.ContainsKey(key))
            {
                ConfigurationException.DuplicateKey(key).LogAndThrow();
                return null;
            }

            _options.Add(key, value);

            return this;
        }

        public ConfigurationBuilder AddOptions(List<KeyValuePair<string, string>> keyValues)
        {
            keyValues.ForEach(keyValue => AddOption(keyValue.Key, keyValue.Value));

            return this;
        }



        public ConfigurationBuilder AddAppSettings()
        {
            NameValueCollection appSettings = ConfigurationManager.AppSettings;

            foreach (string key in appSettings)
            {
                AddOption(key, appSettings[key]);
            }

            return this;
        }

        public ConfigurationBuilder AddJsonFile(string path)
        {
            using (StreamReader file = new StreamReader(path))
            {
                string json = file.ReadToEnd();
                Dictionary<string, string> values = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
                AddOptions(values.ToList());

                return this;
            }
        }

        public ReadOnlyDictionary<string, string> Build()
        {
            HasBeenBuilt = true;
            Configuration.Settings = _options;
            return new ReadOnlyDictionary<string, string>(_options);
        }
    }
}