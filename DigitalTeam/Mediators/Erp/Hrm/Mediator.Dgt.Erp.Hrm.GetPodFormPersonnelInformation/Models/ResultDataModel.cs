using Mediator.Dgt.Erp.Hrm.GetPodFormPersonnelInformation.Models.ResultModels;

namespace Mediator.Dgt.Erp.Hrm.GetPodFormPersonnelInformation.Models
{
    public class ResultData
    {
        public List<ResultPersonnelInformation> PersonnelInformation { get; set; }

        public string ReferenceNumber { get; set; }

        public static ResultData Create(Response data)
        {
            if (data == null)
                return null;

            return new ResultData
            {
                PersonnelInformation = data.Data?.Select(ResultPersonnelInformation.Create).ToList(),
                ReferenceNumber = data.LogIdentity
            };
        }
    }
}
