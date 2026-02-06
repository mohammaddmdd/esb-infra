using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Bi.GetPersonnelInfo.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Result> ResultData { get; set; }

        public static string Set(bool isSuccess, string message, int rsCode, ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(responseModel)
            }.ToJson();
        }
    }

    public class Result
    {
        public string EmployeeName { get; set; }

        public string PersonnelCode { get; set; }

        public string NationalCode { get; set; }

        public string BirthDate { get; set; }

        public string SexName { get; set; }

        public string MarriageName { get; set; }

        public string WorkingStatusName { get; set; }

        public string JobName { get; set; }

        public string Address { get; set; }

        public string MobileNumber { get; set; }

        public string DepartmentCode { get; set; }

        public string StateName { get; set; }

        public string CityName { get; set; }

        public string SupervisorName { get; set; }

        public string DepartmentName { get; set; }

        public static List<Result> Set(ResponseModel responseModel)
        {
            return responseModel?.Report?.Select(x => new Result
            {
                EmployeeName = x.EMPLOYEE_NAME,
                PersonnelCode = x.PERSONNEL_CODE,
                NationalCode = x.NATIONAL_CODE,
                BirthDate = x.BIRTH_DATE,
                SexName = x.SEX_NAME,
                MarriageName = x.MARRIAGE_NAME,
                WorkingStatusName = x.WORKING_STATUS_NAME,
                JobName = x.JOB_NAME,
                Address = x.ADDRESS,
                MobileNumber = x.CELLPHONE_NUMBER,
                DepartmentCode = x.DEPARTMENT_CODE,
                StateName = x.STATE_NAME,
                CityName = x.CITY_NAME,
                SupervisorName = x.SUPERVISOR_NAME,
                DepartmentName = x.DEPARTMENT_NAME,
            }).ToList();
        }
    }


}
