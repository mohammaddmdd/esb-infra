namespace Mediator.Ex.Sitaad.Refahi.GetToken.Models.SubModels
{
    public class ResultData
    {
        public bool? Success { get; set; }

        public string Token { get; set; }

        public string ExpiresAt { get; set; }

        //public bool? Error { get; set; }

        //public string Message { get; set; }

        public static ResultData SetFromResponse(Data data)
        {
            if (data is null)
                return null;

            return new ResultData
            {                
                Success = data.Success,
                Token = data.Token,
                ExpiresAt = data.ExpiresAt
            };
        }

        public static ResultData SetFromRedis(RedisData redisData)
        {
            if (redisData is null)
                return null;

            return new ResultData
            {               
                ExpiresAt = redisData.ExpiresAt,
                Token = redisData.Token,
                Success = redisData.Success
            };
        }
    }
}
