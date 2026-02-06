using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.CoreModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.SSO.RegisterCustomer.Models
{
    public class ResultDataModel
    {
        public string CustomerNumber { get; set; }
        public string FullName { get; set; }
        public string NationalCode { get; set; }
        public string BirthDate { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public List<UserResultModel> Users { get; set; }
        public string MobileNumber { get; set; }
        public string BirthCertificateNumber { get; set; }
        public string BirthCertificateSerial { get; set; }
        public string FatherName { get; set; }
        public string Description { get; set; }
        public List<string> SubSystems { get; set; }
        public string UserType { get; set; }
        public string UserSource { get; set; }
        public string UserCategory { get; set; }
        public string Institution { get; set; }
        public string LatinFullName { get; set; }

        public static ResultDataModel Set(ResponseModel response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                CustomerNumber = response.UserCode,
                FullName = response.FullName,
                NationalCode = response.NationalNumber,
                BirthDate = response.BirthDate,
                BirthCertificateNumber = response.BirthCertificateNumber,
                BirthCertificateSerial = response.BirthCertificateSerial,
                Gender = response.Gender,
                Email = response.Email,
                MobileNumber = response.MobileNumber,
                FatherName = response.FatherName,
                Description = response.Description,
                SubSystems = response.SubSystems,
                Users = response.Users.Select(x => new UserResultModel
                {
                    UserName = x.UserName,
                    AccountType = x.AccountType,
                    UserState = x.UserState,
                    LockedUntil = x.LockedUntil,
                    LoginMethodSubType = x.LoginMethodSubType,
                    AccountId = x.AccountId,
                    UserAccessState = x.UserAccessState,
                    MobileNumber = x.MobileNumber,
                    UserLastStatusChange = x.UserLastStatusChange,
                    UserAccessLastStatusChange = x.UserAccessLastStatusChange,
                    TokenSerialNumber = x.TokenSerialNumber,
                }).ToList(),
                UserType = response.UserType,
                UserSource = response.UserSource,
                UserCategory = response.UserCategory,
                Institution = response.Institution,
                LatinFullName = response.LatinFullName,
            };
        }

        public class UserResultModel
        {
            public string UserName { get; set; }
            public string AccountType { get; set; }
            public string UserState { get; set; }
            public string LockedUntil { get; set; }
            public string LoginMethodSubType { get; set; }
            public string AccountId { get; set; }
            public string UserAccessState { get; set; }
            public string MobileNumber { get; set; }
            public string UserLastStatusChange { get; set; }
            public string UserAccessLastStatusChange { get; set; }
            public string TokenSerialNumber { get; set; }
        }
    }
}



