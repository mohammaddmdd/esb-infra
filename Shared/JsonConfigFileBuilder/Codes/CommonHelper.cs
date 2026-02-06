using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace JsonConfigFileBuilder.Codes
{
    public static class CommonHelper
    {
        public static string ToJson(this object obj)
        {
            var result = "";

            try
            {
                result = JsonConvert.SerializeObject(obj,Formatting.Indented);
            }
            catch (Exception ex)
            {
            }

            return result;
        }

        public static T JsonDeserialize<T>(this string jsonString)
        {
            var result = default(T);
            var errors = new List<string>();
            try
            {
                result = JsonConvert.DeserializeObject<T>(jsonString, new JsonSerializerSettings()
                {
                    Error = delegate (object sender, Newtonsoft.Json.Serialization.ErrorEventArgs args)
                    {
                        var errorPropertyName = !(args.ErrorContext.Member is null) ? args.ErrorContext.Member.ToString() : args.ErrorContext.Path;
                        errors.Add(errorPropertyName);
                        args.ErrorContext.Handled = true;
                    }
                });
            }
            catch (Exception ex)
            {
                ex.Data.Add("Type", typeof(T));
            }

            if (result == null || errors.Any())
            {
                var exception = new JsonSerializationException();
                exception.Data.Add("JsonSerializationRequiredError", errors);
                throw exception;
            }

            return result;
        }
    }
}
