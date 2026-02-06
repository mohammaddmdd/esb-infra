using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.IranianRanking.InquiryEvaluate.Models.SubModels
{
    #region Response

    public class EvaluateInquiryViewModel
    {
        [JsonProperty("personInformation")]
        public PersonInformationResponse PersonInformation { get; set; }

        [JsonProperty("creditStatusPerson")]
        public List<CreditStatusPersonResponse> CreditStatusPerson { get; set; }

        [JsonProperty("inquirySpecification")]
        public List<InquirySpecificationResponse> InquirySpecification { get; set; }

        [JsonProperty("inquiryCreatedDate")]
        public string InquiryCreatedDate { get; set; }

        [JsonProperty("ReportUniqueId")]
        public string ReportUniqueId { get; set; }
    }

    #endregion

    #region Result

    public class EvaluateInquiryViewModelResult
    {        
        public List<CreditStatusPersonResponse> CreditStatusPerson { get; set; }
        public List<InquirySpecificationResponse> InquirySpecification { get; set; }

        public string InquiryCreatedDate { get; set; }

        public string ReportUniqueId { get; set; }
    }

    public class RealPersonAdvanceInquiryViewModelResult : EvaluateInquiryViewModelResult
    {
        public RealPersonInformationResult PersonInformation { get; set; }

        public static RealPersonAdvanceInquiryViewModelResult Set(EvaluateInquiryViewModel EvaluateInquiryViewModel)
        {
            if (EvaluateInquiryViewModel is null)
                return null;

            return new RealPersonAdvanceInquiryViewModelResult()
            {
                PersonInformation = RealPersonInformationResult.Set(EvaluateInquiryViewModel.PersonInformation),
                CreditStatusPerson = EvaluateInquiryViewModel.CreditStatusPerson,
                InquirySpecification = EvaluateInquiryViewModel.InquirySpecification,
                InquiryCreatedDate = EvaluateInquiryViewModel.InquiryCreatedDate,
                ReportUniqueId = EvaluateInquiryViewModel.ReportUniqueId,
            };
        }
    }

    public class LegalPersonAdvanceInquiryViewModelResult : EvaluateInquiryViewModelResult
    {
        public LegalPersonInformationResult PersonInformation { get; set; }

        public static LegalPersonAdvanceInquiryViewModelResult Set(EvaluateInquiryViewModel EvaluateInquiryViewModel)
        {
            if (EvaluateInquiryViewModel is null)
                return null;

            return new LegalPersonAdvanceInquiryViewModelResult()
            {
                PersonInformation = LegalPersonInformationResult.Set(EvaluateInquiryViewModel.PersonInformation),
                CreditStatusPerson = EvaluateInquiryViewModel.CreditStatusPerson,
                InquirySpecification = EvaluateInquiryViewModel.InquirySpecification,
                InquiryCreatedDate = EvaluateInquiryViewModel.InquiryCreatedDate,
                ReportUniqueId = EvaluateInquiryViewModel.ReportUniqueId,
            };
        }
    }

    #endregion
}
