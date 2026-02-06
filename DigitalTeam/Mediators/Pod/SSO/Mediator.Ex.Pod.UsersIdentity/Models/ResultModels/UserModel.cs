using Mediator.Ex.Pod.UsersIdentity.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Pod.UsersIdentity.Models.ResultModels
{
    public class ResultUser
    {
        public string PreferredUsername { get; set; }

        public string GivenName { get; set; }

        public string FamilyName { get; set; }

        public long? Id { get; set; }

        public string Picture { get; set; }

        public bool? PhoneNumberVerified { get; set; }

        public bool? EmailVerified { get; set; }

        public bool? NationalCodeVerified { get; set; }

        public static ResultUser Set(ResponseUser response)
        {
            if (response == null)
                return null;

            return new ResultUser()
            {
                EmailVerified = response.EmailVerified,
                Id = response.Id,
                FamilyName = response.FamilyName,
                GivenName = response.GivenName,
                NationalCodeVerified = response.NationalCodeVerified,
                PhoneNumberVerified = response.PhoneNumberVerified,
                Picture = response.Picture,
                PreferredUsername = response.PreferredUsername
            };
        }
    }
}
