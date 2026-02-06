using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Bi.FetchUserInfo.Models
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
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string BirthCertificateNumber { get; set; }
        public string NationalCode { get; set; }
        public string FatherName { get; set; }
        public string BirthDate { get; set; }
        public string SexName { get; set; }
        public string MarriageName { get; set; }
        public string EducationName { get; set; }
        public string Patrins { get; set; }
        public string JobName { get; set; }
        public string TypeEmployment { get; set; }
        public string SpouseJob { get; set; }
        public string Income { get; set; }
        public string DurationEmployment { get; set; }
        public string PostalCode { get; set; }
        public string StateName { get; set; }
        public string CityName { get; set; }
        public string Address { get; set; }
        public string PhoneNo { get; set; }
        public string CellphoneNo { get; set; }
        public string NecessaryPhone { get; set; }
        public string EmailAddress { get; set; }
        public string JobPhone { get; set; }
        public string PhoneNumSpouseJob { get; set; }


        public static List<Result> Set(ResponseModel responseModel)
        {
            return responseModel?.Report?.Select(x => new Result
            {
                FirstName = x.FIRST_NAME,
                LastName = x.LAST_NAME,
                BirthCertificateNumber = x.BIRTH_CERTIFICATE_NUMBER,
                NationalCode = x.NATIONAL_CODE,
                FatherName = x.FATHER_NAME,
                BirthDate = x.BIRTH_DATE,
                SexName = x.SEX_NAME,
                MarriageName = x.MARRIAGE_NAME,
                EducationName = x.EDUCATION_NAME,
                Patrins = x.PATRINS,
                JobName = x.JOB_NAME,
                TypeEmployment = x.TYPE_EMPLOYMENT,
                SpouseJob = x.SPOUSE_JOB,
                Income = x.INCOME,
                DurationEmployment = x.DURATION_EMPLOYMENT,
                PostalCode = x.POSTAL_CODE,
                StateName = x.STATE_NAME,
                CityName = x.CITY_NAME,
                Address = x.ADDRESS,
                PhoneNo = x.PHONE_NO,
                CellphoneNo = x.CELLPHONE_NO,
                NecessaryPhone = x.NECESSARY_PHONE,
                EmailAddress = x.EMAIL_ADDRESS,
                JobPhone = x.JOB_PHONE,
                PhoneNumSpouseJob = x.PHONE_NUM_SPOUSE_JOB
            }).ToList();
       }
    } 
}