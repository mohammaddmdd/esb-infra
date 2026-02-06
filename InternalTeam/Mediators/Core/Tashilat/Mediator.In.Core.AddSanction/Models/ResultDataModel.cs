
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.AddSanction.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(List response)
        {
            if (response == null || !response.ResponseModel.Any())
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = response.ResponseModel.Select(x =>
                new ResultData
                {
                    CurrencyName = x.CurrencyName,
                    CurrencySwiftCode = x.CurrencySwiftCode,
                    CustomerName = x.CustomerName,
                    CustomerNumber = x.CustomerNumber,
                    FileState = x.FileState,
                    FileStatus = x.FileStatus,
                    LoanTypeCode = x.LoanTypeCode,
                    LoanTypeName = x.LoanTypeName,
                    Number = x.Number,
                    RequestDate = x.RequestDate,
                    RequestedAmount = x.RequestedAmount,
                    RequestedDuration = x.RequestedDuration,
                    Title = x.Title,
                    ManualId = x.ManualId,
                }).ToList()

            };
        }
    }

    public class ResultData
    {
        public string Number { get; set; }
        public string Title { get; set; }
        public string RequestDate { get; set; }
        public string RequestedDuration { get; set; }
        public string LoanTypeCode { get; set; }
        public string LoanTypeName { get; set; }
        public string RequestedAmount { get; set; }
        public string CurrencyName { get; set; }
        public string CurrencySwiftCode { get; set; }
        public string FileState { get; set; }
        public string FileStatus { get; set; }
        public string CustomerNumber { get; set; }
        public string CustomerName { get; set; }
        public string ManualId { get; set; }
       
    }
}
