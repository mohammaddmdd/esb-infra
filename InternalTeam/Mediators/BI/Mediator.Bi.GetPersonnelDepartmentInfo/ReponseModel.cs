using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Bi.GetPersonnelDepartmentInfo
{
   
    public class PersonnelInfo
    {
        public string PERSONNEL_CODE { get; set; }
        public int WORKING_STATUS { get; set; }
        public string EMPLOYEE_NAME { get; set; }
        public string DEPARTMENT_CODE { get; set; }
        public string DEPARTMENT_NAME { get; set; }
        public string JOB_NAME { get; set; }
        public string BRANCH_CODE { get; set; }
        public string BRANCH_NAME { get; set; }
        public string BRANCH_RESPONSIBILITY { get; set; }
        public string BRANCH_ADDRESS { get; set; }

    }


    public class PersonelInfoList
    {
        public List<PersonnelInfo> Report { get; set; }
    }

   
}
