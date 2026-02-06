namespace Mediator.In.Core.ApproveLoanFile.Models
{
    public class ResultDataModel
    {
        public List<SearchLoanFile> Result { get; set; }

        public static ResultDataModel Create(Response responseModel)
        {
            if (responseModel == null || responseModel.SearchLoanFileVO == null || !responseModel.SearchLoanFileVO.Any())
                return null;
            
            return new ResultDataModel
            {
                Result = responseModel.SearchLoanFileVO.Select(x => new SearchLoanFile
                {
                    Number = x.Number,
                    Title = x.Title,
                    RequestDate = x.RequestDate,
                    ApprovedDuration = x.ApprovedDuration,
                    LoanTypeCode = x.LoanTypeCode,
                    LoanTypeName = x.LoanTypeName,
                    RequestedAmount = x.RequestedAmount,
                    ApprovedAmount = x.ApprovedAmount,
                    CurrencyName = x.CurrencyName,
                    CurrencySwiftCode = x.CurrencySwiftCode,
                    FileState = x.FileState,
                    FileStatus = x.FileStatus,
                    CustomerNumber = x.CustomerNumber,
                    CustomerName = x.CustomerName,
                }).ToList()
            };
        }
    }

    public class SearchLoanFile
    {
        public string Number { get; set; }
        public string Title { get; set; }
        public string RequestDate { get; set; }
        public string ApprovedDuration { get; set; }
        public string LoanTypeCode { get; set; }
        public string LoanTypeName { get; set; }
        public string RequestedAmount { get; set; }
        public string ApprovedAmount { get; set; }
        public string CurrencyName { get; set; }
        public string CurrencySwiftCode { get; set; }
        public string FileState { get; set; }
        public string FileStatus { get; set; }
        public string CustomerNumber { get; set; }
        public string CustomerName { get; set; }
    }
}

