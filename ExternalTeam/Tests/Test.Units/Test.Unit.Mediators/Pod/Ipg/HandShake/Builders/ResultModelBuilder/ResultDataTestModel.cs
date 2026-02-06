using Mediator.Ex.PodIpg.HandShake.Models;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Pod.Ipg.HandShake.Builders.ResultModelBuilder
{
    public class ResultDataTest
    {
        public string Algorithm { get; set; }

        public ResultDataClientTest Client { get; set; }

        public ResultDataDeviceTest Device { get; set; }

        public long? ExpiresIn { get; set; }

        public string KeyFormat { get; set; }

        public string KeyId { get; set; }

        public string PublicKey { get; set; }

        public static ResultDataTest Set(Response response)
        {
            if (response == null)
                return null;

            return new ResultDataTest()
            {
                Algorithm = response.Algorithm,
                Client = ResultDataClientTest.Set(response.Client),
                Device = ResultDataDeviceTest.Set(response.Device),
                ExpiresIn = response.ExpiresIn,
                KeyFormat = response.KeyFormat,
                KeyId = response.KeyId,
                PublicKey = response.PublicKey
            };
        }
    }

    public class ResultDataClientTest
    {
        public bool? Active { get; set; }

        public List<string> AllowedGrantTypes { get; set; }

        public List<string> AllowedRedirectUris { get; set; }

        public List<string> AllowedScopes { get; set; }

        public bool? CaptchaEnabled { get; set; }

        public string ClientId { get; set; }

        public string Icon { get; set; }

        public long? Id { get; set; }

        public string LoginUrl { get; set; }

        public string Name { get; set; }

        public bool? PkceEnabled { get; set; }

        public List<string> Roles { get; set; }

        public bool? SignupEnabled { get; set; }

        public string SupportNumber { get; set; }

        public bool? TwoFaEnabled { get; set; }

        public string Url { get; set; }

        public long? UserId { get; set; }

        public static ResultDataClientTest Set(Client client)
        {
            if (client == null)
                return null;

            return new ResultDataClientTest()
            {
                Active = client.Active,
                AllowedGrantTypes = client.AllowedGrantTypes,
                Name = client.Name,
                AllowedRedirectUris = client.AllowedRedirectUris,
                AllowedScopes = client.AllowedScopes,
                CaptchaEnabled = client.CaptchaEnabled,
                ClientId = client.ClientId,
                Icon = client.Icon,
                Id = client.Id,
                LoginUrl = client.LoginUrl,
                PkceEnabled = client.PkceEnabled,
                Roles = client.Roles,
                SignupEnabled = client.SignupEnabled,
                SupportNumber = client.SupportNumber,
                TwoFaEnabled = client.TwoFaEnabled,
                Url = client.Url,
                UserId = client.UserId
            };
        }
    }

    public class ResultDataDeviceTest
    {
        public string AppVersion { get; set; }

        public bool? Current { get; set; }

        public long? Id { get; set; }

        public string Ip { get; set; }

        public string Language { get; set; }

        public long? LastAccessTime { get; set; }

        public ResultDataLocationTest Location { get; set; }

        public string Name { get; set; }

        public string Os { get; set; }

        public string OsVersion { get; set; }

        public string Uid { get; set; }

        public static ResultDataDeviceTest Set(Device device)
        {
            if (device == null)
                return null;

            return new ResultDataDeviceTest()
            {
                AppVersion = device.AppVersion,
                Current = device.Current,
                Id = device.Id,
                Ip = device.Ip,
                Language = device.Language,
                LastAccessTime = device.LastAccessTime,
                Location = ResultDataLocationTest.Set(device.Location),
                Name = device.Name,
                Os = device.Os,
                OsVersion = device.OsVersion,
                Uid = device.Uid
            };
        }
    }

    public class ResultDataLocationTest
    {
        public long? Lat { get; set; }

        public long? Lon { get; set; }

        public string CountryCode { get; set; }

        public string Name { get; set; }

        public static ResultDataLocationTest Set(Location location)
        {
            if (location == null)
                return null;

            return new ResultDataLocationTest()
            {
                CountryCode = location.CountryCode,
                Lat = location.Lat,
                Lon = location.Lon,
                Name = location.Name
            };
        }
    }
}