using Mediator.Dgt.Erp.Hrm.GetPodFormPersonnelInformation.Models.ResponseModels;

namespace Mediator.Dgt.Erp.Hrm.GetPodFormPersonnelInformation.Models.ResultModels
{
    public class ResultPersonnelInformation
    {
        public string EmployeeName { get; set; }

        public string EnglishEmployeeName { get; set; }

        public long? PersonnelCode { get; set; }

        public long? EmployeeWorkPlaceCode { get; set; }

        public string EmployeeWorkPlaceName { get; set; }

        public string JobName { get; set; }

        public string CellPhone { get; set; }

        public string Email { get; set; }

        public string WorkingStatus { get; set; }

        public string GenderType { get; set; }

        public string JobTitle { get; set; }

        public static ResultPersonnelInformation Create(ResponsePersonnelInformation data)
        {
            if (data == null)
                return null;

            return new ResultPersonnelInformation
            {
                EmployeeName = data.EmployeeName,
                EnglishEmployeeName = data.EnglishEmployeeName,
                PersonnelCode = data.PersonnelCode,
                EmployeeWorkPlaceCode = data.EmployeeWorkPlaceCode,
                EmployeeWorkPlaceName = data.EmployeeWorkPlaceName,
                JobName = data.JobName,
                CellPhone = data.CellPhone,
                Email = data.Email,
                WorkingStatus = data.WorkingStatus,
                GenderType = data.GenderType,
                JobTitle = data.JobTitle,
            };
        }
    }
}
