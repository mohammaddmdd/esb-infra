using Digital.Test.Unit.Shared.Resources;
using System;
using System.Collections;
using System.Linq;

namespace Digital.Test.Unit.Shared.Helpers
{
    public class ProviderHelper
    {
        public static string GetErrorCode(string providerSource)
        {
            var resource = new System.Resources.ResourceManager($"Digital.Test.Unit.Shared.Resources.ThirdParty.{providerSource}", System.Reflection.Assembly.GetAssembly(typeof(RsCodeResource)));
                
            var rsCode = "0";

            var RsCodes = resource.GetResourceSet(System.Threading.Thread.CurrentThread.CurrentCulture, true, true).OfType<DictionaryEntry>();

            if (RsCodes.Any())
            {
                Random random = new Random();
                var index = random.Next(0, RsCodes.Count()-1);
                rsCode = RsCodes.ElementAt(index).Key.ToString();
            }

            return rsCode;
        }

    }
}
