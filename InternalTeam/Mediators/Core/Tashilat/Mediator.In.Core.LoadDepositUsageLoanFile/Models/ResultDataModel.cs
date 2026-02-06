using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.LoadDepositUsageLoanFile.Models
{
    public class ResultDataModel
    {
        public List<SearchLoanFile> Result { get; set; }

        public static ResultDataModel Create(List response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                Result = response.SearchLoanFileVO?.Select(x =>
                new SearchLoanFile
                {
                    Number = x.Number,
                    FileState = x.FileState,
                    FileStatus = x.FileStatus,
                }).ToList()
            };
        }
        public class SearchLoanFile
        {
            public string Number { get; set; }
            public string FileState { get; set; }
            public string FileStatus { get; set; }
        }
    }
}
