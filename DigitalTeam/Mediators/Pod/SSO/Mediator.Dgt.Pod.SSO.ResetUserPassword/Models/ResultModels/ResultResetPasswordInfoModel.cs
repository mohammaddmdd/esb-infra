namespace Mediator.Dgt.Pod.SSO.ResetUserPassword.Models.ResultModels
{
    public class ResultResetPasswordInfo
    {
        public long? ExpiresIn { get; set; }

        public string Identity { get; set; }

        public string Type { get; set; }

        public long? UserId { get; set; }

        public bool? SentBefore { get; set; }

        public long? CodeLength { get; set; }

        public string Url { get; set; }

        public static ResultResetPasswordInfo Create(Response data)
        {
            if (data == null)
                return null;

            return new ResultResetPasswordInfo()
            {
                Identity = data.Identity,
                Type = data.Type,
                UserId = data.UserId,
                SentBefore = data.SentBefore,
                CodeLength = data.CodeLength,
                ExpiresIn = data.ExpiresIn,
                Url = data.Url
            };
        }
    }
}
