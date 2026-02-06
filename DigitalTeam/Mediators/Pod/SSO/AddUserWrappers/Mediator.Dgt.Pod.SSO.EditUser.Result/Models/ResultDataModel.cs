using Mediator.Dgt.Pod.SSO.EditUser.Result.Models.ResultUsersIdentityModels;
using System.Linq;

namespace Mediator.Dgt.Pod.SSO.EditUser.Result.Models
{
    public class ResultData
    {
        public string AccessToken { get; set; }

        public string DeviceUid { get; set; }

        public long? ExpiresIn { get; set; }

        public string IdToken { get; set; }

        public string Scope { get; set; }

        public string TokenType { get; set; }

        public string SsoId { get; set; }

        internal static ResultData Create(UsersIdentityResultData data)
        {
            if (data == null)
                return null;

            return new ResultData
            {
                AccessToken = data?.SocialInfoList?.FirstOrDefault()?.Tokens?.AccessToken,
                IdToken = data?.SocialInfoList?.FirstOrDefault()?.Tokens?.IdToken,
                SsoId = data?.SsoId,
                Scope = data?.Scope,
                TokenType = null,
                DeviceUid = null,
                ExpiresIn = null
            };
        }
    }
}