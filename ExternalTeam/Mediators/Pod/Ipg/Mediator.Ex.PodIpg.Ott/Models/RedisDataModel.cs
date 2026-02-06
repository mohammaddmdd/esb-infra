using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.PodIpg.Ott.Models
{
    public class RedisData
    {
        public string ReferenceNumber { get; set; }

        public int Count { get; set; }

        public string Ott { get; set; }

        public static RedisData Set(Response response)
        {
            if (response == null)
                return null;

            return new RedisData()
            {
                Count = response.Count,
                Ott = !string.IsNullOrWhiteSpace(response.Ott) ? response.Ott : null,
                ReferenceNumber = !string.IsNullOrWhiteSpace(response.ReferenceNumber) ? response.ReferenceNumber : null
            };
        }
    }
}
