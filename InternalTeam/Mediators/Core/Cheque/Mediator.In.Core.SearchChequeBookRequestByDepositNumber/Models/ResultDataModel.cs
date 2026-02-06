namespace Mediator.In.Core.SearchChequeBookRequestByDepositNumber.Models
{
    public class ResultData
    {
        public string RequestCode { get; set; }
        public string CommittedDepositNumber { get; set; }
        public string RequestDate { get; set; }
        public string RequestBranch { get; set; }
        public string PersonnelCode { get; set; }
        public string ChequeType { get; set; }
        public string ChequeBookCount { get; set; }
        public string Status { get; set; }
        public string StatusReasonCode { get; set; }
        public string StatusDescription { get; set; }
    }

    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }
        public static ResultDataModel Set(List<ApiChequeBookRequestVO> response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                Result = response.Select(x => new ResultData
                {
                    RequestCode = x.RequestCode,
                    CommittedDepositNumber = x.CommittedDepositNumber,
                    RequestDate = x.RequestDate,
                    RequestBranch = x.RequestBranch,
                    PersonnelCode = x.PersonnelCode,
                    ChequeType = x.ChequeType,
                    ChequeBookCount = x.ChequeBookCount,
                    Status = x.Status,
                    StatusReasonCode = x.StatusReasonCode,
                    StatusDescription = x.StatusDescription
                }).ToList()
            };
        }
    }
}


