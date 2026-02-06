namespace Mediator.In.ModernBanking.CreateUser.Models
{
    public class ResultDataModel
    {
        public string Password { get; set; }


        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                Password = response.Password
            };
        }
    }
}
