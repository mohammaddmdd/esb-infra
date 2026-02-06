using Mediator.Dgt.Erp.Hrm.GetPodFormPersonnelInformation.Models.ResponseModels;

namespace Mediator.Dgt.Erp.Hrm.GetPodFormPersonnelInformation.Models.ResultModels
{
    public class ResultPodFormPersonnelInformation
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

        public static ResultPodFormPersonnelInformation Create(ResponsePodFormPersonnelInformation data)
        {
            if (data == null)
                return null;

            return new ResultPodFormPersonnelInformation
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
                GenderType = data.GenderType
            };
        }
    }
}
