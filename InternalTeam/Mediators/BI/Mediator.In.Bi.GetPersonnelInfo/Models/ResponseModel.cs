using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Bi.GetPersonnelInfo.Models
{
    public class Report
    {
       
        
        public string EMPLOYEE_NAME { get; set; }
       
        public string PERSONNEL_CODE { get; set; }
       
        public string NATIONAL_CODE { get; set; }

        public string BIRTH_DATE { get; set; }

        public string SEX_NAME { get; set; }

        public string MARRIAGE_NAME { get; set; }

        public string WORKING_STATUS_NAME { get; set; }

        public string JOB_NAME { get; set; }

        public string ADDRESS { get; set; }

        public string CELLPHONE_NUMBER { get; set; }

        public string DEPARTMENT_CODE { get; set; }

        public string STATE_NAME { get; set; }

        public string CITY_NAME { get; set; }

        public string SUPERVISOR_NAME { get; set; }

        public string DEPARTMENT_NAME { get; set; }

    }

    public class ResponseModel
    {
        public List<Report> Report { get; set; }
    }
}
