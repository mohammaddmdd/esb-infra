namespace Mediator.Dgt.Pod.SSO.AddThings.Result.Models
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

        internal static ResultData Create(string ssoId)
        {
            if (ssoId == null)
                return null;

            return new ResultData
            {
                SsoId = ssoId
            };
        }
    }
}