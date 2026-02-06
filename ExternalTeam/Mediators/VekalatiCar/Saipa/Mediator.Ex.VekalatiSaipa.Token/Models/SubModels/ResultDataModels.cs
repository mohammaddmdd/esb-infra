
namespace Mediator.Ex.VekalatiSaipa.Token.Models.SubModels
{
    public class ResultDataModel
    {
        public string Token { get; set; }

        public static ResultDataModel Set(string token)
        {
            if (string.IsNullOrEmpty(token)) return null;
            return new ResultDataModel { Token = token };
        }
    }
}
