using Newtonsoft.Json;
using System;

namespace Digital.Test.Unit.Shared.Helpers
{
    internal static class SharedExtensions
    {
        public static string ToJson(this object obj)
        {
            var result = "";

            try
            {
                result = JsonConvert.SerializeObject(obj);
            }
            catch (Exception ex)
            {
            }

            return result;
        }

        public static int ToSafeInt(this string obj)
        {
            int.TryParse(obj, out int res);
            return res;
        }
    }
}