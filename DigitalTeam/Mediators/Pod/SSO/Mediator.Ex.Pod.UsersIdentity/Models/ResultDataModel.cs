using Mediator.Ex.Pod.UsersIdentity.Models.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Ex.Pod.UsersIdentity.Models
{
    public class ResultData
    {
        public string PreferredUserName { get; set; }

        public long? Id { get; set; }

        public string SsoId { get; set; }

        public string GivenName { get; set; }

        public string FamilyName { get; set; }

        public string PhoneNumber { get; set; }

        public bool? PhoneNumberVerified { get; set; }

        public string PhoneNumberPending { get; set; }

        public string Email { get; set; }

        public bool? EmailVerified { get; set; }

        public string EmailPending { get; set; }

        public string EmailSystem { get; set; }

        public string UserMetadata { get; set; }

        public List<object> Roles { get; set; }

        public string NationalCode { get; set; }

        public bool? NationalCodeVerified { get; set; }

        public string ForeignCode { get; set; }

        public bool? ForeignCodeVerified { get; set; }

        public string ExchangeCode { get; set; }

        public bool? ExchangeCodeVerified { get; set; }

        public string SejamCode { get; set; }

        public bool? SejamCodeVerified { get; set; }

        public bool? PhysicalVerified { get; set; }

        public bool? HasPassword { get; set; }

        public long? ReferrerId { get; set; }

        public long? CreatorId { get; set; }

        public List<object> EmailVerifiers { get; set; }

        public List<object> PhoneNumberVerifiers { get; set; }

        public List<object> NationalCodeVerifiers { get; set; }

        public List<object> ForeignCodeVerifiers { get; set; }

        public List<object> PhysicalVerifiers { get; set; }

        public List<object> ExchangeCodeVerifiers { get; set; }

        public List<object> SejamCodeVerifiers { get; set; }

        public long? UpdatedAt { get; set; }

        public ResultLegalInfo LegalInfo { get; set; }

        public List<ResultSocialInfo> SocialInfoList { get; set; }

        public string Scope { get; set; }

        public string BirthDate { get; set; }

        public string ZoneInfo { get; set; }

        public ResultThingInfo ThingInfo { get; set; }

        public List<ResultLegalInquireStatus> LegalInquireStatus { get; set; }

        public bool? Active { get; set; }

        public string ClientMetadata { get; set; }

        public string SignatureImage { get; set; }

        public string Picture { get; set; }


        public static ResultData Set(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                Active = response.Active,
                BirthDate = response.BirthDate,
                ClientMetadata = response.ClientMetadata,
                CreatorId = response.CreatorId,
                Email = response.Email,
                EmailPending = response.EmailPending,
                EmailSystem = response.EmailSystem,
                EmailVerified = response.EmailVerified,
                EmailVerifiers = response.EmailVerifiers,
                ExchangeCode = response.ExchangeCode,
                ExchangeCodeVerified = response.ExchangeCodeVerified,
                ExchangeCodeVerifiers = response.ExchangeCodeVerifiers,
                FamilyName = response.FamilyName,
                ForeignCode = response.ForeignCode,
                ForeignCodeVerified = response.ForeignCodeVerified,
                ForeignCodeVerifiers = response.ForeignCodeVerifiers,
                GivenName = response.GivenName,
                HasPassword = response.HasPassword,
                Id = response.Id,
                LegalInfo = ResultLegalInfo.Set(response.LegalInfo),
                LegalInquireStatus = response.LegalInquireStatus?.Select(ResultLegalInquireStatus.Set).ToList(),
                NationalCode = response.NationalCode,
                NationalCodeVerified = response.NationalCodeVerified,
                NationalCodeVerifiers = response.NationalCodeVerifiers,
                PhoneNumber = response.PhoneNumber,
                PhoneNumberPending = response.PhoneNumberPending,
                PhoneNumberVerified = response.PhoneNumberVerified,
                PhoneNumberVerifiers = response.PhoneNumberVerifiers,
                PhysicalVerified = response.PhysicalVerified,
                PhysicalVerifiers = response.PhysicalVerifiers,
                PreferredUserName = response.PreferredUserName,
                ReferrerId = response.ReferrerId,
                Roles = response.Roles,
                Scope = response.Scope,
                SejamCode = response.SejamCode,
                SejamCodeVerified = response.SejamCodeVerified,
                SejamCodeVerifiers = response.SejamCodeVerifiers,
                SignatureImage = response.SignatureImage,
                SocialInfoList = response.SocialInfoList?.Select(ResultSocialInfo.Set).ToList(),
                SsoId = response.Sub,
                ThingInfo = ResultThingInfo.Set(response.ThingInfo),
                UpdatedAt = response.UpdatedAt,
                UserMetadata = response.UserMetadata,
                ZoneInfo = response.ZoneInfo,
                Picture = response.Picture
            };
        }
    }
}
