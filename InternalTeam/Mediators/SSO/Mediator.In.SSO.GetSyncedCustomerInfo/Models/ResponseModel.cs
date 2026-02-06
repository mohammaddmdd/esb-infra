using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.SSO.GetSyncedCustomerInfo.Models
{
    public class AdditionalDatum
    {
        public string paramPath { get; set; }
        public string paramName { get; set; }
        public string paramDesc { get; set; }
    }
    public class ResponseModel
    {
        [JsonProperty("successful")]
        public string Successful { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("time")]
        public long Time { get; set; }

        [JsonProperty("additionalData")]
        public List<AdditionalDatum> AdditionalData { get; set; }

        [JsonProperty("userCode")]
        public string UserCode { get; set; }

        [JsonProperty("fullName")]
        public string FullName { get; set; }

        [JsonProperty("nationalNumber")]
        public string NationalNumber { get; set; }

        [JsonProperty("birthDate")]
        public string BirthDate { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("users")]
        public List<User> Users { get; set; }

        [JsonProperty("mobileNumber")]
        public string MobileNumber { get; set; }

        [JsonProperty("birthCertificateNumber")]
        public string BirthCertificateNumber { get; set; }

        [JsonProperty("birthCertificateSerial")]
        public string BirthCertificateSerial { get; set; }

        [JsonProperty("fatherName")]
        public string FatherName { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("subSystems")]
        public List<string> SubSystems { get; set; }

        [JsonProperty("userSource")]
        public string UserSource { get; set; }

        [JsonProperty("userCategory")]
        public string UserCategory { get; set; }

        [JsonProperty("institution")]
        public string Institution { get; set; }
        
        [JsonProperty("latinFullName")]
        public string LatinFullName { get; set; }
    }

    public class User
    {
        [JsonProperty("userName")]
        public string UserName { get; set; }

        [JsonProperty("accountType")]
        public string AccountType { get; set; }

        [JsonProperty("userState")]
        public string UserState { get; set; }

        [JsonProperty("lockedUntil")]
        public string LockedUntil { get; set; }

        [JsonProperty("loginMethodSubType")]
        public string LoginMethodSubType { get; set; }

        [JsonProperty("accountId")]
        public string AccountId { get; set; }

        [JsonProperty("userAccessState")]
        public string UserAccessState { get; set; }

        [JsonProperty("mobileNumber")]
        public string MobileNumber { get; set; }

        [JsonProperty("userLastStatusChange")]
        public string UserLastStatusChange { get; set; }

        [JsonProperty("userAccessLastStatusChange")]
        public string UserAccessLastStatusChange { get; set; }
    }
}