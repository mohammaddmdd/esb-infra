using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Ex.Sahand.Verification.Helpers
{
    public static class CommonHelper
    {
        public static bool TryParseJObject(string obj, out JObject jObject)
        {
            try
            {
                jObject = JObject.Parse(obj);
                return true;
            }
            catch (Exception ex)
            {
                jObject = null;
                return false;
            }
        }
    }
}
