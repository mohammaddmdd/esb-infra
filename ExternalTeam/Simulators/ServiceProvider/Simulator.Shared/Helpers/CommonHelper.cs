using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simulator.Shared.Helpers
{
    public static class CommonHelper
    {
        public static bool ToBool(this IConfiguration configuration, string key)
        {
            return bool.Parse(configuration.GetSection(key).Value);
        }
    }
}
