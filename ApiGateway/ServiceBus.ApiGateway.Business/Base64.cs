using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business
{
    public static class Base64
    {
        public static bool TryParse(string s, out byte[] result)
        {
            try
            {
                result = Convert.FromBase64String(s);
                return true;
            }
            catch (Exception)
            {
                result = default;
                return false;
            }
        }
    }
}