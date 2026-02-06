using Mediator.Ex.PodIpg.AcceptOtp.Models.ResultModels;

namespace Mediator.Ex.PodIpg.AcceptOtp.Models
{
    public class ResultData
    {
        public CodeResult Code { get; set; }

        public AccessTokenResult AccessToken { get; set; }

        public static ResultData Set(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                Code = CodeResult.Set(response),
                AccessToken = AccessTokenResult.Set(response)
            };
        }
    }
}
