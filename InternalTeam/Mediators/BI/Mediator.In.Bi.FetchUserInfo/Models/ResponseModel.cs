using System.Collections.Generic;

namespace Mediator.In.Bi.FetchUserInfo.Models
{
    public class Report
    {
        public string FIRST_NAME { get; set; }
        public string LAST_NAME { get; set; }
        public string BIRTH_CERTIFICATE_NUMBER { get; set; }
        public string NATIONAL_CODE { get; set; }
        public string FATHER_NAME { get; set; }
        public string BIRTH_DATE { get; set; }
        public string SEX_NAME { get; set; }
        public string MARRIAGE_NAME { get; set; }
        public string EDUCATION_NAME { get; set; }
        public string PATRINS { get; set; }
        public string JOB_NAME { get; set; }
        public string TYPE_EMPLOYMENT { get; set; }
        public string SPOUSE_JOB { get; set; }
        public string INCOME { get; set; }
        public string DURATION_EMPLOYMENT { get; set; }
        public string POSTAL_CODE { get; set; }
        public string STATE_NAME { get; set; }
        public string CITY_NAME { get; set; }
        public string ADDRESS { get; set; }
        public string PHONE_NO { get; set; }
        public string CELLPHONE_NO { get; set; }
        public string NECESSARY_PHONE { get; set; }
        public string EMAIL_ADDRESS { get; set; }
        public string JOB_PHONE { get; set; }
        public string PHONE_NUM_SPOUSE_JOB { get; set; }
    
    }

    public class ResponseModel
    {
        public List<Report> Report { get; set; }
    }
}
