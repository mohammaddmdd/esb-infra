using System;

namespace Mediator.Pol.CbiGetToken.Models
{
    public class RedisData
    {
        public string AccessToken { get; set; }
        public TimeSpan TimeDiff { get; set; }

        public static RedisData Set(string accessToken, TimeSpan timeDiff)
        {
            return new RedisData { AccessToken = accessToken, TimeDiff = timeDiff };
        }
    }
}
