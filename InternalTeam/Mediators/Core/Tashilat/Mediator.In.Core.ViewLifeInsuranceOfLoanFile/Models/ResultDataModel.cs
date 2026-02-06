namespace Mediator.In.Core.ViewLifeInsuranceOfLoanFile.Models
{
    public class ResultDataModel
    {
        public string FileNumber { get; set; }
        public bool LifeInsuranceNeeded { get; set; }
        public bool HasLifeInsurance { get; set; }
        public string InsuranceAmount { get; set; }
        public string BreakPeriodAmount { get; set; }
        public string TaxAmount { get; set; }
        public string CompanyName { get; set; }
        public string LifeInsuranceReceiveTypeValue { get; set; }
        public string DeathDate { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                FileNumber = responseModel.FileNumber,
                LifeInsuranceNeeded = responseModel.LifeInsuranceNeeded,
                HasLifeInsurance = responseModel.HasLifeInsurance,
                InsuranceAmount = responseModel.InsuranceAmount,
                BreakPeriodAmount = responseModel.BreakPeriodAmount,
                TaxAmount = responseModel.TaxAmount,
                CompanyName = responseModel.CompanyName,
                LifeInsuranceReceiveTypeValue = responseModel.LifeInsuranceReceiveTypeValue,
                DeathDate = responseModel.DeathDate
            };
        }
    }
}
