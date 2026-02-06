using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace JwtGenerator.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class JwtController : ControllerBase
    {
        //Jwt/GenerateToken
        [Route("GenerateToken")]
        [HttpGet]
        public string GenerateToken()
        {

            //var mySecret = "asdv234234^&%&^%&^hjsdfb2%%%";
            //var mySecurityKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(mySecret));

            //var myIssuer = "Dotin-Esb";
            //var myAudience = "ESBClient";

            //var tokenHandler = new JwtSecurityTokenHandler();
            //var tokenDescriptor = new SecurityTokenDescriptor
            //{
            //    Subject = new ClaimsIdentity(new Claim[]
            //    {
            //new Claim(ClaimTypes.NameIdentifier, "test"),
            //new Claim("ApiKey","11111111-1111-1111-1111-111111111111"),
            //    }),
            //    Expires = DateTime.UtcNow.AddDays(7),
            //    Issuer = myIssuer,
            //    Audience = myAudience,
            //    SigningCredentials = new SigningCredentials(mySecurityKey, SecurityAlgorithms.RsaSha256)
            //};

            //var token = tokenHandler.CreateToken(tokenDescriptor);
            //return token.Id;



            //=========================================================================================================================
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();
            using RSA rsa = RSA.Create();

            var publicKey = configuration.GetSection("PublicKey").Value; 
           rsa.FromXmlString(publicKey);
           var rsaPublicKey = rsa.ExportParameters(false);
           var rsaPrivateKey = rsa.ExportParameters(true);

           var signingCredentials = new SigningCredentials(new RsaSecurityKey(rsa), SecurityAlgorithms.RsaSha256)
           {
               CryptoProviderFactory = new CryptoProviderFactory { CacheSignatureProviders = false }
           };

           var now = DateTime.Now;
           var unixTimeSeconds = new DateTimeOffset(now).ToUnixTimeSeconds();

           var jwt = new JwtSecurityToken(
               audience: "ESB-Client",
               issuer: "Dotin-ESB",
               claims: new Claim[] {
                   new Claim(JwtRegisteredClaimNames.Iat, unixTimeSeconds.ToString(), ClaimValueTypes.Integer64),
                   new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                   new Claim("ApiKey", "11111111-1111-1111-1111-111111111111")
               },
               notBefore: now,
               expires: now.AddMinutes(30),
               signingCredentials: signingCredentials
           );


           string token = new JwtSecurityTokenHandler().WriteToken(jwt);
           return token; 
        }
    }


}

