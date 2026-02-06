using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.CCA.AnalysisOfAssetsAndDebts.Models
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
                        StaticGapReportId = x.StaticGapReportId,
                        Title = x.Title,
                        Type = x.Type,
                        ColumnId = x.ColumnId,
                        ColumnName = x.ColumnName,
                        ColumnValue = x.ColumnValue,
                        ColumnPriority = x.ColumnPriority,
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
        public string StaticGapReportId { get; set; }
        public string Title { get; set; }
        public string Type { get; set; }
        public string ColumnId { get; set; }
        public string ColumnName { get; set; }
        public string ColumnValue { get; set; }
        public string ColumnPriority { get; set; }
        public string Priority { get; set; }
    }
}