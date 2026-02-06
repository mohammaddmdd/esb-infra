using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.CCA.CreateLoanAssuranceRatioReport.Models
{
    public class ResultDataModel
    {
        public List<DataResultDataModel> Result { get; set; }

        public List<string> ErrorMessages { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response != null && response.Data != null)
            {
                return new ResultDataModel
                {
                    Result = response.Data.Count == 0 ? null : response.Data?.Select(x => new DataResultDataModel
                    {
                        LoanAssuranceRatioReportId = x.LoanAssuranceRatioReportId,
                        Title = x.Title,
                        CurrentValue = x.CurrentValue,
                        ComparisonValue = x.ComparisonValue,
                        IsReal = x.IsReal,
                        Priority = x.Priority
                    }).ToList()
                };
            }
            if (response != null && response.Errors != null && response.Errors.Any())
            {
                return new ResultDataModel
                {
                    ErrorMessages = response.Errors
                };
            }
            else return new ResultDataModel
            {
                Result = null
            };
        }
    }

    public class DataResultDataModel
    {
        public string LoanAssuranceRatioReportId { get; set; }
        public string Title { get; set; }
        public string CurrentValue { get; set; }
        public string ComparisonValue { get; set; }
        public string IsReal { get; set; }
        public string Priority { get; set; }
    }
}