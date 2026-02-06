using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.DownloadHashFiles.Models
{
    public class ResultDataModel
    {
        public List<DocumentResultData> Result { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null || !response.Documents.Any())
                return null;


            return new ResultDataModel
            {
                Result = response.Documents?.Select(x => new DocumentResultData { HashFile = x.HashFile}).ToList()
            };
        }

    }

    public class DocumentResultData
    {
        public string HashFile { get; set; }
    }
}