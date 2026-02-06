using System.Collections.Generic;

namespace Mediator.Ex.Pod.UsersIdentity.Result.Models.ResultUsersIdentityModels
{
    public class UsersIdentityResultPodProfile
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

        public UsersIdentityResultLegalInfo LegalInfo { get; set; }

        public string Scope { get; set; }

        public string BirthDate { get; set; }

        public string ZoneInfo { get; set; }

        public UsersIdentityResultThingInfo ThingInfo { get; set; }

        public string ClientMetadata { get; set; }

        public string SignatureImage { get; set; }
    }
}