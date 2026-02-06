namespace Mediator.Ex.PodIpg.Ott.Models
{
    public class ResultData
    {
        public int Count { get; set; }

        public string ReferenceNumber { get; set; }

        public string Ott { get; set; }

        internal static ResultData Create(Response response)
        {
            if (response == null) return null;

            return new ResultData
            {
                Count = response.Count,
                Ott = !string.IsNullOrEmpty(response.Ott) ? response.Ott : null,
                ReferenceNumber = !string.IsNullOrEmpty(response.ReferenceNumber) ? response.ReferenceNumber : null
            };
        }

        internal static ResultData Create(RedisData redisData)
        {
            if (redisData == null) return null;

            return new ResultData
            {
                Count = redisData.Count,
                Ott = redisData.Ott,
                ReferenceNumber = redisData.ReferenceNumber
            };
        }
    }
}
