namespace Mediator.Ex.Sitaad.Refahi.GetToken.Models.SubModels
{
    public class RedisData
    {
        public bool? Success { get; set; }

        public string Token { get; set; }

        public string ExpiresAt { get; set; }

        public bool? Error { get; set; }

        public string Message { get; set; }

        public static RedisData Set(Data data)
        {
            if (data is null)
                return null;

            return new RedisData
            {
                Success = data.Success,
                Token = data.Token,
                ExpiresAt = data.ExpiresAt,
                Error = data.Error,
                Message = data.Message                
            };
        }
    }
}
