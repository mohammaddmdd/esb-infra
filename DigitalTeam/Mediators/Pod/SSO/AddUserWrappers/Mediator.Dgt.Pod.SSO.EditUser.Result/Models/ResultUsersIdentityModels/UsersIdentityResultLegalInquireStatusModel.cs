namespace Mediator.Dgt.Pod.SSO.EditUser.Result.Models.ResultUsersIdentityModels
{
    public class UsersIdentityResultLegalInquireStatus
    {
        public string Status { get; set; }

        public long? LastUpdateTime { get; set; }

        public long? InquiryTime { get; set; }

        public long? InsertTime { get; set; }

        public string LegalAuthority { get; set; }

        public string NationalCode { get; set; }

        public string BirthDate { get; set; }

        public string PhoneNumber { get; set; }

        public string SerialNumber { get; set; }

        public string ForeignCode { get; set; }

        public string LegalAuthorityResult { get; set; }

        public string TrackerId { get; set; }

        public string LegalImageUrl { get; set; }

        public string LegalVideoUrl { get; set; }

        public UsersIdentityResultUser User { get; set; }

        public long? TryCount { get; set; }

        public string InquiryTimeShamsi { get; set; }

        public string InquiryType { get; set; }

        public string InsertTimeShamsi { get; set; }

        public string LastUpdateTimeShamsi { get; set; }
    }
}