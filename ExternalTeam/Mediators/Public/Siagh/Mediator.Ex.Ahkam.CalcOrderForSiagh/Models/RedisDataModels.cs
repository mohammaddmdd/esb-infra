using System;

namespace Mediator.Ex.Ahkam.CalcOrderForSiagh.Models
{
    public class RedisData
    {
        public string TrxId { get; set; }
        public DateTime InsertTime { get; set; }

        public static RedisData Create(string tid)
        {
            return new RedisData
            {
                TrxId = tid,
                InsertTime = DateTime.Now
            };
        }
    }
}
