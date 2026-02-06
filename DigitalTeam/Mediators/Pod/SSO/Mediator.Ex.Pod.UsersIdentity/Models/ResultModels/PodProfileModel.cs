using Mediator.Ex.Pod.UsersIdentity.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Ex.Pod.UsersIdentity.Models.ResultModels
{
    public class ResultPodProfile
    {
        public string PreferredUsername { get; set; }

        public long? Id { get; set; }

        public string GivenName { get; set; }

        public string FamilyName { get; set; }

        public string PhoneNumber { get; set; }

        public bool? PhoneNumberVerified { get; set; }

        public string PhoneNumberPending { get; set; }

        public string Email { get; set; }

        public bool? EmailVerified { get; set; }

        public string EmailPending { get; set; }

        public string EmailSystem { get; set; }

        public string Picture { get; set; }

        public string UserMetadata { get; set; }

        public List<object> Roles { get; set; }

        public string NationalCode { get; set; }

        public bool? NationalCodeVerified { get; set; }

        public bool? HasPassword { get; set; }

        public long? ReferrerId { get; set; }

        public long? CreatorId { get; set; }

        public List<object> EmailVerifiers { get; set; }

        public List<object> PhoneNumberVerifiers { get; set; }

        public List<object> NationalCodeVerifiers { get; set; }

        public List<object> PhysicalVerifiers { get; set; }

        public long? UpdatedAt { get; set; }

        public ResultLegalInfo LegalInfo { get; set; }

        public string Scope { get; set; }

        public string BirthDate { get; set; }

        public string ZoneInfo { get; set; }

        public ResultThingInfo ThingInfo { get; set; }

        public string ClientMetadata { get; set; }

        public string SignatureImage { get; set; }

        public static ResultPodProfile Set(ResponsePodProfile response)
        {
            if (response == null)
                return null;

            return new ResultPodProfile()
            {
                BirthDate = response.BirthDate,
                ClientMetadata = response.ClientMetadata,
                PhoneNumber = response.PhoneNumber,
                NationalCode = response.NationalCode,
                CreatorId = response.CreatorId,
                Email = response.Email,
                EmailPending = response.EmailPending,
                EmailSystem = response.EmailSystem,
                EmailVerified = response.EmailVerified,
                EmailVerifiers = response.EmailVerifiers,
                FamilyName = response.FamilyName,
                GivenName = response.GivenName,
                HasPassword = response.HasPassword,
                Id = response.Id,
                LegalInfo = ResultLegalInfo.Set(response.LegalInfo),
                NationalCodeVerified = response.NationalCodeVerified,
                NationalCodeVerifiers = response.NationalCodeVerifiers,
                PhoneNumberPending = response.PhoneNumberPending,
                PhoneNumberVerified = response.PhoneNumberVerified,
                PhoneNumberVerifiers = response.PhoneNumberVerifiers,
                PhysicalVerifiers = response.PhysicalVerifiers,
                Picture = response.Picture,
                PreferredUsername = response.PreferredUsername,
                ReferrerId = response.ReferrerId,
                Roles = response.Roles,
                Scope = response.Scope,
                SignatureImage = response.SignatureImage,
                ThingInfo = ResultThingInfo.Set(response.ThingInfo),
                UpdatedAt = response.UpdatedAt,
                UserMetadata = response.UserMetadata,
                ZoneInfo = response.ZoneInfo
            };
        }
    }
}
