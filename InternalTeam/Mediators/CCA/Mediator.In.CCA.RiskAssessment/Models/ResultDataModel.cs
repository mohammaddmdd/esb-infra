using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.CCA.RiskAssessment.Models
{
    public class ResultDataModel
    {
        public string BusinessId { get; set; }
        public string CustomerNumber { get; set; }
        public string RiskAssessmentModelType { get; set; }
        public string RiskAssessmentModelTitle { get; set; }
        public string CalculateDateTime { get; set; }
        public string InherentRisk { get; set; }
        public bool? IsExistCustomerOnSuspectList { get; set; }
        public string SuspectInherentRisk { get; set; }
        public string CreatedDateTime { get; set; }
        public string ModifiedDateTime { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null || responseModel.Data == null)
                return null;

            return new ResultDataModel() 
            {
                BusinessId = responseModel.Data.BusinessId,
                CustomerNumber = responseModel.Data.CustomerNumber,
                RiskAssessmentModelType = responseModel.Data.RiskAssessmentModelType,
                RiskAssessmentModelTitle = responseModel.Data.RiskAssessmentModelTitle,
                CalculateDateTime = responseModel.Data.CalculateDateTime,
                InherentRisk = responseModel.Data.InherentRisk,
                IsExistCustomerOnSuspectList = responseModel.Data.IsExistCustomerOnSuspectList.ToSafeBool(),
                SuspectInherentRisk = responseModel.Data.SuspectInherentRisk,
                CreatedDateTime = responseModel.Data.CreatedDateTime,
                ModifiedDateTime = responseModel.Data.ModifiedDateTime
            };
        }
    }
}


