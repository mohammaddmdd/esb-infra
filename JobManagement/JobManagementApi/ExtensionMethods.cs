using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JobManagementApi
{
    public static class ExtensionMethods
    {
        public static T JsonDeserialize<T>(this string jsonString)
        {
            var result = default(T);
            List<string> errors = new List<string>();
            try
            {
                result = JsonConvert.DeserializeObject<T>(jsonString, new JsonSerializerSettings()
                {
                    Error = delegate (object sender, Newtonsoft.Json.Serialization.ErrorEventArgs args)
                    {
                        string displayName = string.Empty;
                        //GetPropertyValue(typeof(T), args.ErrorContext.Member.ToString(), ref displayName);
                        //if (!string.IsNullOrWhiteSpace(displayName))
                        //    errors.Add(displayName);
                        errors.Add(args.ErrorContext.Member.ToString());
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
