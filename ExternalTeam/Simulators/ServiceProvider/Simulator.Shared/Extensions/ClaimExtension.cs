using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Simulator.Shared.Enums;

namespace Simulator.Shared.Extensions
{
    public static class ClaimExtension
    {
        private static JwtSecurityToken GetTokenData(HttpRequest httpRequest)
        {
            var authorization = httpRequest.Headers["authorization"].First();
            var authorizationValue = authorization.Split(' ')[1];
            var token = new JwtSecurityTokenHandler().ReadJwtToken(authorizationValue);
            return token;
        }

        public static string GetClaimUsername(this HttpRequest httpRequest)
        {
            var token = GetTokenData(httpRequest);
            var username = token.Claims.Where(c => c.Type == ClaimTypes.Name).First().Value;
            return username;
        }

        public static Role GetClaimUserRole(this HttpRequest httpRequest)
        {
            var token = GetTokenData(httpRequest);
            var role = token.Claims.Where(c => c.Type == ClaimTypes.Role).First().Value;
            return Enum.Parse<Role>(role);
        }
        public static int GetClaimUserArea(this HttpRequest httpRequest)
        {
            var token = GetTokenData(httpRequest);
            var area = token.Claims.Where(c => c.Type == "AreaId").First().Value;
            return area.ToSafeInt();
        }
        public static string GetClaimUserAreaName(this HttpRequest httpRequest)
        {
            var token = GetTokenData(httpRequest);
            var area = token.Claims.Where(c => c.Type == "AreaName").First().Value;
            return area;
        }
    }
}
