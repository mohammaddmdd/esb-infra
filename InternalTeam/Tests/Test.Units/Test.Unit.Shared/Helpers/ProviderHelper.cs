using Test.Unit.Shared.Resources;
using System;
using System.Collections;
using System.Linq;
using System.Collections.Generic;

namespace Test.Unit.Shared.Helpers
{
    public class ProviderHelper
    {
        public static string GetRsCode(string providerSource, string prefixCoreResponse, List<string> SuccsessRsCodes = null)
        {
            var resource = new System.Resources.ResourceManager($"Test.Unit.Shared.Resources.ThirdParty.{providerSource}", System.Reflection.Assembly.GetAssembly(typeof(RsCodeResource)));

            var rsCode = "0";

            List<ProviderResource> RsCodes = new List<ProviderResource>();
            var ResourceData = resource.GetResourceSet(System.Threading.Thread.CurrentThread.CurrentCulture, true, true).OfType<DictionaryEntry>();
            if (prefixCoreResponse.ToLower() == "ge")
            {
                RsCodes = new List<DictionaryEntry>(ResourceData).Select(e => new ProviderResource() { Key = e.Key.ToString().ToLower(), Value = e.Value.ToString().ToLower() }).ToList().Where(e => e.Key.StartsWith(prefixCoreResponse.ToLower()) || e.Key.Contains("EXCEPTION")).ToList();
            }
            else
            {
                RsCodes = new List<DictionaryEntry>(ResourceData).Select(e => new ProviderResource() { Key = e.Key.ToString().ToLower(), Value = e.Value.ToString().ToLower() }).ToList().Where(e => e.Key.StartsWith(prefixCoreResponse.ToLower()) && SuccsessRsCodes?.Any(x => x.Equals(e.Key, StringComparison.OrdinalIgnoreCase)) == false).ToList();
            }
            if (RsCodes.Any())
            {
                Random random = new Random();
                var index = random.Next(0, RsCodes.Count() - 1);
                rsCode = RsCodes.ElementAt(index).Key.ToString().ToUpper();
            }

            return rsCode;
        }
    }

    internal class ProviderResource
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
