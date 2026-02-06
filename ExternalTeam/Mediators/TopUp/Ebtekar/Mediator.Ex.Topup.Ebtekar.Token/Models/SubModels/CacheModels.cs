using System;
namespace Mediator.Ex.Topup.Ebtekar.Token.Models.SubModels
{
    public class CacheRedis
    {
        public string Access_token { get; set; }

        public string Token_type { get; set; }

        public string Refresh_token { get; set; }

        public DateTime Issued { get; set; }

        public DateTime Expires { get; set; }

        public static CacheRedis Set(Response response)
        {
            if (response == null) return null;

            return new CacheRedis
            {
                Access_token = response.Access_token,
                Token_type = response.Token_type,
                Refresh_token = response.Refresh_token,
                Issued = response.Issued,
                Expires = response.Expires
            };
        }
    }
}
