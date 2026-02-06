using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.HandShake.Models
{
    public class Response
    {
        [JsonProperty("algorithm")]
        public string Algorithm { get; set; }

        [JsonProperty("client")]
        public Client Client { get; set; }

        [JsonProperty("device")]
        public Device Device { get; set; }

        [JsonProperty("expires_in")]
        public long? ExpiresIn { get; set; }

        [JsonProperty("keyFormat")]
        public string KeyFormat { get; set; }

        [JsonProperty("keyId")]
        public string KeyId { get; set; }

        [JsonProperty("publicKey")]
        public string PublicKey { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("error_description")]
        public string ErrorDescription { get; set; }
    }

    public class Client
    {
        [JsonProperty("active")]
        public bool? Active { get; set; }

        [JsonProperty("allowedGrantTypes")]
        public List<string> AllowedGrantTypes { get; set; }

        [JsonProperty("allowedRedirectUris")]
        public List<string> AllowedRedirectUris { get; set; }

        [JsonProperty("allowedScopes")]
        public List<string> AllowedScopes { get; set; }

        [JsonProperty("captchaEnabled")]
        public bool? CaptchaEnabled { get; set; }

        [JsonProperty("client_id")]
        public string ClientId { get; set; }

        [JsonProperty("icon")]
        public string Icon { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("loginUrl")]
        public string LoginUrl { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("pkceEnabled")]
        public bool? PkceEnabled { get; set; }

        [JsonProperty("roles")]
        public List<string> Roles { get; set; }

        [JsonProperty("signupEnabled")]
        public bool? SignupEnabled { get; set; }

        [JsonProperty("supportNumber")]
        public string SupportNumber { get; set; }

        [JsonProperty("twoFAEnabled")]
        public bool? TwoFaEnabled { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("userId")]
        public long? UserId { get; set; }
    }

    public class Device
    {
        [JsonProperty("appVersion")]
        public string AppVersion { get; set; }

        [JsonProperty("current")]
        public bool? Current { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("ip")]
        public string Ip { get; set; }

        [JsonProperty("language")]
        public string Language { get; set; }

        [JsonProperty("lastAccessTime")]
        public long? LastAccessTime { get; set; }

        [JsonProperty("location")]
        public Location Location { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("os")]
        public string Os { get; set; }

        [JsonProperty("osVersion")]
        public string OsVersion { get; set; }

        [JsonProperty("uid")]
        public string Uid { get; set; }
    }

    public class Location
    {
        [JsonProperty("lat")]
        public long? Lat { get; set; }

        [JsonProperty("lon")]
        public long? Lon { get; set; }

        [JsonProperty("countrycode")]
        public string CountryCode { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }
}
