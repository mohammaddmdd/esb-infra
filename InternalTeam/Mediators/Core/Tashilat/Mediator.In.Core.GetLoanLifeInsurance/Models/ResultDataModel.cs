using Newtonsoft.Json;


namespace Mediator.In.Core.GetLoanLifeInsurance.Models
{
    public class ResultDataModel
    {
        public string BranchName { get; set; }
      
        public string BranchCode { get; set; }
       
        public string FileNumber { get; set; }
       
        public string FileStatus { get; set; }
      
        public string LifeInsuranceNumber { get; set; }
      
        public string GrantDate { get; set; }
     
        public string RealGrantDate { get; set; }
       
        public string Amount { get; set; }
       
        public string Duration { get; set; }
       
        public string InstallmentAmount { get; set; }
       
        public string LifeInsuranceAmount { get; set; }
       
        public string CompanyName { get; set; }
       
        public string LifeInsuranceReceiveType { get; set; }
       
        public string Address { get; set; }
       
        public string TaxLifeInsurance { get; set; }
       
        public string RemainingLifeInsuranceAmount { get; set; }
       
        public string PayedLifeInsuranceAmount { get; set; }
       
        public string LifeInsurancePenaltyAmount { get; set; }
       
        public string LifeInsurancePayedPenaltyAmount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string FirstName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LastName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Title { get; set; }
       
        public string NationalCode { get; set; }
       
        public string BirthDateOrRegisterDate { get; set; }
       
        public string RegisterLocation { get; set; }
       
        public string Name { get; set; }
       
        public string Branch { get; set; }
       
        public string Time { get; set; }
       
        public string CurrentDate { get; set; }
       
        public string InsuredAmount { get; set; }
       
        public string CertificateNumberOrRegisterationNumber { get; set; }
       
        public string PrePaymentGrantDate { get; set; }
       
        public string PrePaymentCompanyName { get; set; }
       
        public string PrePaymentAmount { get; set; }
       
        public string PrePaymentInsuredAmount { get; set; }
       
        public string PrePaymentDuration { get; set; }
       
        public string PrePaymentLifeInsuranceAmount { get; set; }
       
        public string PrePaymentInstallmentAmount { get; set; }
       
        public string PrePaymentTaxLifeInsurance { get; set; }
       
        public string PrePaymentLifeInsuranceReceiveType { get; set; }
       
        public string PrePaymentRemainingLifeInsuranceAmount { get; set; }
       
        public string PrePaymentPayedLifeInsuranceAmount { get; set; }
       
        public string PrePaymentLifeInsurancePenaltyAmount { get; set; }
       
        public string PrePaymentLifeInsurancePayedPenaltyAmount { get; set; }


        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            var resultData = new ResultDataModel
            {
                Address = response.Address,
                Amount = response.Amount,
                BirthDateOrRegisterDate = response.BirthDateOrRegisterDate,
                Branch = response.Branch,
                BranchCode = response.BranchCode,
                BranchName = response.BranchName,
                CompanyName = response.CompanyName,
                CurrentDate = response.CurrentDate,
                Duration = response.Duration,
                FileNumber = response.FileNumber,
                FileStatus = response.FileStatus,
                FirstName = response.FirstName,
                LastName = response.LastName,
                Title = response.Title,
                GrantDate = response.GrantDate,
                InstallmentAmount = response.InstallmentAmount,
                LifeInsuranceAmount = response.LifeInsuranceAmount,
                LifeInsuranceNumber = response.LifeInsuranceNumber,
                LifeInsurancePayedPenaltyAmount = response.LifeInsurancePayedPenaltyAmount,
                LifeInsurancePenaltyAmount = response.LifeInsurancePenaltyAmount,
                LifeInsuranceReceiveType = response.LifeInsuranceReceiveType,
                Name = response.Name,
                NationalCode = response.NationalCode,
                PayedLifeInsuranceAmount = response.PayedLifeInsuranceAmount,
                RealGrantDate = response.RealGrantDate,
                RegisterLocation = response.RegisterLocation,
                RemainingLifeInsuranceAmount = response.RemainingLifeInsuranceAmount,
                TaxLifeInsurance = response.TaxLifeInsurance,
                Time = response.Time,
                InsuredAmount = response.InsuredAmount,
                CertificateNumberOrRegisterationNumber = response.CertificateNumberOrRegisterationNumber,
                PrePaymentAmount = response.PrePaymentAmount,
                PrePaymentCompanyName = response.PrePaymentCompanyName,
                PrePaymentDuration = response.PrePaymentDuration,
                PrePaymentGrantDate = response.PrePaymentGrantDate,
                PrePaymentInstallmentAmount = response.PrePaymentInstallmentAmount,
                PrePaymentInsuredAmount = response.PrePaymentInsuredAmount,
                PrePaymentLifeInsuranceAmount = response.PrePaymentLifeInsuranceAmount,
                PrePaymentLifeInsurancePayedPenaltyAmount = response.PrePaymentLifeInsurancePayedPenaltyAmount,
                PrePaymentLifeInsurancePenaltyAmount = response.PrePaymentLifeInsurancePenaltyAmount,
                PrePaymentLifeInsuranceReceiveType = response.PrePaymentLifeInsuranceReceiveType,
                PrePaymentPayedLifeInsuranceAmount = response.PrePaymentPayedLifeInsuranceAmount,
                PrePaymentRemainingLifeInsuranceAmount = response.PrePaymentRemainingLifeInsuranceAmount,
                PrePaymentTaxLifeInsurance = response.PrePaymentTaxLifeInsurance
                
            };
            if (IsAllNullOrEmpty(resultData))
                return null;
            else 
                return resultData;
        }

       private static bool IsAllNullOrEmpty(ResultDataModel resultDataModel)
        {
            return (resultDataModel.Address == null &&
                resultDataModel.Amount == null &&
                resultDataModel.BirthDateOrRegisterDate == null &&
                resultDataModel.Branch == null &&
                resultDataModel.BranchCode == null &&
                resultDataModel.BranchName == null &&
                resultDataModel.CompanyName == null &&
                resultDataModel.CurrentDate == null &&
                resultDataModel.Duration == null &&
                resultDataModel.FileNumber == null &&
                resultDataModel.FileStatus == null &&
                resultDataModel.FirstName == null &&
                resultDataModel.LastName == null &&
                resultDataModel.Title == null &&
                resultDataModel.GrantDate == null &&
                resultDataModel.InstallmentAmount == null &&
                resultDataModel.LifeInsuranceAmount == null &&
                resultDataModel.LifeInsuranceNumber == null &&
                resultDataModel.LifeInsurancePayedPenaltyAmount == null &&
                resultDataModel.LifeInsurancePenaltyAmount == null &&
                resultDataModel.LifeInsuranceReceiveType == null &&
                resultDataModel.Name == null &&
                resultDataModel.NationalCode == null &&
                resultDataModel.PayedLifeInsuranceAmount == null &&
                resultDataModel.RealGrantDate == null &&
                resultDataModel.RegisterLocation == null &&
                resultDataModel.RemainingLifeInsuranceAmount == null &&
                resultDataModel.TaxLifeInsurance == null &&
                resultDataModel.Time == null &&
                resultDataModel.InsuredAmount == null &&
                resultDataModel.CertificateNumberOrRegisterationNumber == null &&
                resultDataModel.PrePaymentAmount == null &&
                resultDataModel.PrePaymentCompanyName == null &&
                resultDataModel.PrePaymentDuration == null &&
                resultDataModel.PrePaymentGrantDate == null &&
                resultDataModel.PrePaymentInstallmentAmount == null &&
                resultDataModel.PrePaymentInsuredAmount == null &&
                resultDataModel.PrePaymentLifeInsuranceAmount == null &&
                resultDataModel.PrePaymentLifeInsurancePayedPenaltyAmount == null &&
                resultDataModel.PrePaymentLifeInsurancePenaltyAmount == null &&
                resultDataModel.PrePaymentLifeInsuranceReceiveType == null &&
                resultDataModel.PrePaymentPayedLifeInsuranceAmount == null &&
                resultDataModel.PrePaymentRemainingLifeInsuranceAmount == null &&
                resultDataModel.PrePaymentTaxLifeInsurance == null) ;
            
        }
    }


}
