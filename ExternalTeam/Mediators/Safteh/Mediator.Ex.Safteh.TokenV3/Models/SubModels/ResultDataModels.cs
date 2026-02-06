namespace Mediator.Ex.Safteh.TokenV3.Models.SubModels
{
    public class ResultData
    {
        public string Token { get; set; }

        public static ResultData SetRedisData(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return null;

            return new ResultData
            {
                Token = token
            };
        }
        public static ResultData Create(Response response)
        {
            if (response is null || string.IsNullOrWhiteSpace(response.Token))
                return null;

            return new ResultData
            {
                Token = response.Token
            };
        }
    }
}

