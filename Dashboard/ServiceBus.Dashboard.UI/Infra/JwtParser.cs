using Microsoft.IdentityModel.Tokens;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace ServiceBus.Dashboard.UI.Infra
{
    public static class JwtParser
    {
        public static IEnumerable<Claim> ParseClaimsFromJwt(string tokenString, string jwtKey, string jwtEncryptkey, string jwtAudience, string jwtIssuer)
        {
            var _jwtSettingOptions = new
            {
                JwtKey = jwtKey, //"SOME_RANDOM_KEY_DO_NOT_SHAREhdkfjggkjdfghgf",
                JwtEncryptkey = jwtEncryptkey,//"16CharEncryptkeyAlihkfdfgkl",
                JwtAudience = jwtAudience,//"http://yourdomain.com",
                JwtIssuer = jwtIssuer,//"http://yourdomain.com"
            };

            var secretKey = Encoding.UTF8.GetBytes(_jwtSettingOptions.JwtKey);
            var encryptionkey = Encoding.UTF8.GetBytes(_jwtSettingOptions.JwtEncryptkey);

            //var claims = new List<Claim>();
            //var payload = jwt.Split('.')[1];

            //var jsonBytes = ParseBase64WithoutPadding(payload);

            //var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);
            //claims.AddRange(keyValuePairs.Select(kvp => new Claim(kvp.Key, kvp.Value.ToString())));
            //return claims;

            var jwt = new JwtSecurityToken(tokenString);
            var tokenValidationParameters = new TokenValidationParameters()
            {
                ValidAudiences = new string[]
                {
                    _jwtSettingOptions.JwtAudience
                },
                ValidIssuers = new string[]
                {
                    _jwtSettingOptions.JwtIssuer
                },
                IssuerSigningKey = new SymmetricSecurityKey(secretKey),
                // This is the decryption key
                TokenDecryptionKey = new SymmetricSecurityKey(encryptionkey)
            };

            SecurityToken validatedToken;
            var handler = new JwtSecurityTokenHandler();

            handler.ValidateToken(tokenString, tokenValidationParameters, out validatedToken);

            return jwt.Claims;
        }
        private static byte[] ParseBase64WithoutPadding(string base64)
        {
            switch (base64.Length % 4)
            {
                case 2: base64 += "=="; break;
                case 3: base64 += "="; break;
            }
            return Convert.FromBase64String(base64);
        }
    }
}
