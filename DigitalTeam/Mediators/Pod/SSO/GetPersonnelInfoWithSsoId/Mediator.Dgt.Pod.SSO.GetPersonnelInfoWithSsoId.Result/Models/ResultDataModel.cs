using Mediator.Dgt.Pod.SSO.GetPersonnelInfoWithSsoId.Result.Models.GetPersonnelInfoModels;
using Mediator.Dgt.Pod.SSO.GetPersonnelInfoWithSsoId.Result.Models.UsersIdentityModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.Pod.SSO.GetPersonnelInfoWithSsoId.Result.Models
{
    public class ResultData
    {
        public string PersonnelCode { get; set; }

        public string NationalCode { get; set; }

        public string BirthDate { get; set; }

        public string SexName { get; set; }

        public string MarriageName { get; set; }

        public string WorkingStatusName { get; set; }

        public string Address { get; set; }

        public string MobileNumber { get; set; }

        public string StateName { get; set; }

        public string CityName { get; set; }

        public string SupervisorName { get; set; }

        public string EmployeeName { get; set; }

        public string DepartmentCode { get; set; }

        public string DepartmentName { get; set; }

        public string JobName { get; set; }

        public string UserName { get; set; }

        public string Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        internal static ResultData Create(GetPersonnelInfoResultData getPersonnelInfoResultData, UsersIdentityResultData usersIdentityResultData)
        {
            if (getPersonnelInfoResultData == null && usersIdentityResultData == null)
                return null;

            var resultData = new ResultData();

            if (getPersonnelInfoResultData != null)
            {
                resultData.Address = getPersonnelInfoResultData.Address;
                resultData.BirthDate = getPersonnelInfoResultData.BirthDate;
                resultData.CityName = getPersonnelInfoResultData.CityName;
                resultData.DepartmentCode = getPersonnelInfoResultData.DepartmentCode;
                resultData.DepartmentName = getPersonnelInfoResultData.DepartmentName;
                resultData.EmployeeName = getPersonnelInfoResultData.EmployeeName;
                resultData.JobName = getPersonnelInfoResultData.JobName;
                resultData.MarriageName = getPersonnelInfoResultData.MarriageName;
                resultData.NationalCode = getPersonnelInfoResultData.NationalCode;
                resultData.PersonnelCode = getPersonnelInfoResultData.PersonnelCode;
                resultData.SexName = getPersonnelInfoResultData.SexName;
                resultData.WorkingStatusName = getPersonnelInfoResultData.WorkingStatusName;
                resultData.SupervisorName = getPersonnelInfoResultData.SupervisorName;
                resultData.StateName = getPersonnelInfoResultData.StateName;
                resultData.MobileNumber = getPersonnelInfoResultData.MobileNumber;
            }

            if (usersIdentityResultData != null)
            {
                resultData.Id = usersIdentityResultData.Id?.ToSafeString();
                resultData.UserName = usersIdentityResultData.PreferredUserName;
                resultData.FirstName = usersIdentityResultData.GivenName;
                resultData.LastName = usersIdentityResultData.FamilyName;
            }

            return resultData;
        }
    }
}