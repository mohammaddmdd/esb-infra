using Mediator.Dgt.Pod.SSO.SignInWithSign.Models;

namespace Digital.Test.Unit.Mediators.Pod.SSO.SignInWithSign.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccessful(Response response)
        {
            return new ResultData
            {
                AccessToken = response.AccessToken,
                TokenType = response.TokenType,
                Scope = response.Scope,
                RefreshToken = response.RefreshToken,
                IdToken = response.IdToken,
                ExpiresIn = response.ExpiresIn,
                DeviceUid = response.DeviceUid,
                ActionUrl = response.ActionUrl,
                Code = response.Code
            };
        }
    }
}
