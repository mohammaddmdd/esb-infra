using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;
using System.Collections.Generic;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultModels
{
    public class ResultCustomerProfile
    {
        public long? Version { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string EmailUnverified { get; set; }

        public string PhoneNumber { get; set; }

        public string NationalCode { get; set; }

        public string NationalCodeVerified { get; set; }

        public string Gender { get; set; }

        public ResultAddress Address { get; set; }

        public string NickName { get; set; }

        public string BirthDate { get; set; }

        public long? Score { get; set; }

        public long? FollowingCount { get; set; }

        public ResultCustomerProfileImageInfo ImageInfo { get; set; }

        public string ProfileImage { get; set; }

        public string JoinDate { get; set; }

        public string CellphoneNumber { get; set; }

        public string CellphoneNumberUnverified { get; set; }

        public long? UserId { get; set; }

        public string Sheba { get; set; }

        public bool? Guest { get; set; }

        public bool? ChatSendEnable { get; set; }

        public bool? ChatReceiveEnable { get; set; }

        public string Username { get; set; }

        public string SsoId { get; set; }

        public long? SsoIssuerCode { get; set; }

        public string ClientMetadata { get; set; }

        public ResultLegalInfo LegalInfo { get; set; }

        public ResultFinancialLevel FinancialLevel { get; set; }

        public string ReadOnlyFields { get; set; }

        public string Religion { get; set; }

        public string Title { get; set; }

        public string Education { get; set; }

        public string BirthCountry { get; set; }

        public string RegisterCityLocation { get; set; }

        public string RegisterStateLocation { get; set; }

        public string NationalityCountry { get; set; }

        public string Surname { get; set; }

        public string MaritalStatus { get; set; }

        public string SerialType { get; set; }

        public string RegisterZoneNumber { get; set; }

        public string ResidentialStatus { get; set; }

        public List<ResultJob> Jobs { get; set; }

        public string PasargadCustomerNumber { get; set; }

        public string CustomerGroupType { get; set; }

        public string ShahabCode { get; set; }

        public bool? RegisteredInSayyah { get; set; }

        public ResultThingProfile ThingProfile { get; set; }

        public bool? Follower { get; set; }

        public static ResultCustomerProfile Create(ResultInquiryAccount data)
        {
            if (data == null)
                return null;

            return new ResultCustomerProfile() { };
        }
    }
}