namespace Mediator.Ex.SmartTurn.GetToken.Models.SubModels
{
    public class ResultData
    {
        public string Token { get; set; }

        public string RefreshToken { get; set; }

        public long? ExpireTime { get; set; }

        public static ResultData Set(Response response)
        {
            if (response?.Data is null)
                return null;

            return new ResultData
            {
                Token = response.Data.Token,
                RefreshToken = response.Data.RefreshToken,
                ExpireTime = response.Data.ExpireTime,
            };
        }
    }
}
