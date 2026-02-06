namespace Mediator.Ex.EmploymentFacilities.Token.Models.SubModels
{
    public class ResultData
    {
        public string Token { get; set; }

        public static ResultData Create(Data response)
        {
            if (string.IsNullOrWhiteSpace(response?.Token))
                return null;

            return new ResultData
            {
                Token = response.Token,
            };
        }

        public static ResultData SetRedisData(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return null;

            return new ResultData
            {
                Token = token
            };
        }
    }    
}
