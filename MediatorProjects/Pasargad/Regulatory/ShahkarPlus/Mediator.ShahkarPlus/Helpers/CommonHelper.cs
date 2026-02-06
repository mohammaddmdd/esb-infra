using System;
using System.Text;

namespace Mediator.ShahkarPlus.Helpers
{
    public class CommonHelper
    {
        public static string CreatRequestId(string key)
        {
            return $"{key}{DateTime.Now:yyyyMMddHHmmssffffff}";
        }        
    }
}
