using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.CCA.GetLoanAssuranceRatioReportFile.Models
{
    public class ResultDataModel
    {
        public string FileName { get; set; }
        public string FileData { get; set; }
        public string Extension { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response != null && response.Data != null)
            {
                return new ResultDataModel
                {
                    FileName = response.Data.FileName,
                    FileData = response.Data.FileData,
                    Extension = response.Data.Extension
                };
            }
            return null;
        }
    }
}